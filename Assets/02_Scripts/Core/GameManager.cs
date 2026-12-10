using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TankAttack
{
    public class GameManager : MonoBehaviourPunCallbacks
    {
        public static GameManager Instance { get; private set; }

        private const string TankPrefabName = "Tank";

        [SerializeField] private Button _leaveRoomButton;
        [SerializeField] private TextMeshProUGUI _playerListText;
        [SerializeField] private TextMeshProUGUI _messageListText;
        [SerializeField] private TMP_InputField _chatMessageInput;
        [SerializeField] private Button _sendMessageButton;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (_chatMessageInput != null)
            {
                _chatMessageInput.onSubmit.AddListener(OnSendMessage);
            }

            if (_sendMessageButton != null)
            {
                _sendMessageButton.onClick.AddListener(OnSendMessageButtonClick);
            }

            if (!PhotonNetwork.InRoom) return;

            DisplayRoomInfo();
            DisplayPlayerList();
            SpawnTank();
        }

        private void OnEnable()
        {
            if (_leaveRoomButton != null)
            {
                _leaveRoomButton.onClick.AddListener(RequestExitRoom);
            }
        }

        private void OnDisable()
        {
            if (_leaveRoomButton != null)
            {
                _leaveRoomButton.onClick.RemoveListener(RequestExitRoom);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            if (_chatMessageInput != null)
            {
                _chatMessageInput.onSubmit.RemoveListener(OnSendMessage);
            }

            if (_sendMessageButton != null)
            {
                _sendMessageButton.onClick.RemoveListener(OnSendMessageButtonClick);
            }
        }

        private void OnSendMessageButtonClick()
        {
            if (_chatMessageInput != null)
            {
                OnSendMessage(_chatMessageInput.text);
            }
        }

        private void OnSendMessage(string msg)
        {
            if (string.IsNullOrWhiteSpace(msg) || !PhotonNetwork.InRoom) return;

            string msgText = $"<color=#00ff00>[{PhotonNetwork.NickName}]</color>: {msg}";
            SendMessageByRPC(msgText);

            _chatMessageInput.text = "";
            _chatMessageInput.ActivateInputField();
        }

        private void RequestExitRoom()
        {
            if (!PhotonNetwork.InRoom) return;

            SendMessageByRPC($"<color=#00ff00>[{PhotonNetwork.NickName}]</color>님이 퇴장했습니다.");
            PhotonNetwork.LeaveRoom();
        }

        public override void OnLeftRoom()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (Application.CanStreamedLevelBeLoaded("01_Scenes/Lobby"))
            {
                SceneManager.LoadScene("01_Scenes/Lobby");
            }
            else
            {
                Debug.LogError("Lobby 씬이 Build Settings에 등록되어 있지 않습니다.");
            }
        }

        private void DisplayPlayerList()
        {
            if (_playerListText == null) return;

            string playerList = "";

            foreach (var player in PhotonNetwork.PlayerList)
            {
                string color = player.IsMasterClient ? "#ff0000" : "#00ff00";
                playerList += $"<color={color}>{player.NickName}</color>\n";
            }

            _playerListText.text = playerList;
        }

        private void DisplayRoomInfo()
        {
            if (!PhotonNetwork.InRoom || UIManager.Instance == null) return;

            var room = PhotonNetwork.CurrentRoom;
            UIManager.Instance.roomNameText.text = $"{room.Name} ({room.PlayerCount}/{room.MaxPlayers})";
        }

        private void SpawnTank()
        {
            Vector3 pos = new Vector3(
                Random.Range(-100f, 100f),
                10.0f,
                Random.Range(-100f, 100f));

            PhotonNetwork.Instantiate(TankPrefabName, pos, Quaternion.identity);
        }

        public void SendMessageByRPC(string msg)
        {
            if (photonView != null)
            {
                photonView.RPC(nameof(DisplayMessage), RpcTarget.AllBufferedViaServer, msg);
            }
        }

        [PunRPC]
        private void DisplayMessage(string msg)
        {
            if (_messageListText != null)
            {
                _messageListText.text += $"{msg}\n";
            }
        }

        public override void OnPlayerEnteredRoom(Player newPlayer)
        {
            DisplayRoomInfo();
            DisplayPlayerList();
        }

        public override void OnPlayerLeftRoom(Player otherPlayer)
        {
            DisplayRoomInfo();
            DisplayPlayerList();
        }
    }
}