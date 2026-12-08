using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankAttack.Lobby
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [SerializeField] private TMP_InputField _nickName;
        [SerializeField] private TMP_InputField _roomName;
        [SerializeField] private Button _loginButton;
        [SerializeField] private Button _createRoomButton;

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
            _loginButton.onClick.AddListener(OnLoginButtonClick);
            _createRoomButton.onClick.AddListener(OnCreateRoomButtonClick);

            _nickName.text = PlayerPrefs.GetString("NICKNAME", "");
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            if (_loginButton != null)
            {
                _loginButton.onClick.RemoveListener(OnLoginButtonClick);
            }

            if (_createRoomButton != null)
            {
                _createRoomButton.onClick.RemoveListener(OnCreateRoomButtonClick);
            }
        }

        private void OnLoginButtonClick()
        {
            GameEvents.RaiseOnLoginRequest(GetValidNickName());
        }

        private void OnCreateRoomButtonClick()
        {
            string nickName = GetValidNickName();
            string roomName = string.IsNullOrWhiteSpace(_roomName.text)
                ? $"ROOM_{Random.Range(0, 1001)}"
                : _roomName.text;

            GameEvents.RaiseOnCreateRoomRequest(nickName, roomName);
        }

        public string GetValidNickName()
        {
            string nickName = string.IsNullOrWhiteSpace(_nickName.text)
                ? $"PLAYER_{Random.Range(0, 1001):0000}"
                : _nickName.text.Trim();

            PlayerPrefs.SetString("NICKNAME", nickName);
            return nickName;
        }
    }
}
