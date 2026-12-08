using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankAttack
{
    public class RoomData : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _roomNameText;

        private RoomInfo _roomInfo;
        private Button _joinButton;

        public RoomInfo RoomInfo
        {
            get => _roomInfo;
            set
            {
                _roomInfo = value;

                if (_roomNameText != null && _roomInfo != null)
                {
                    _roomNameText.text = $"{_roomInfo.Name} ({_roomInfo.PlayerCount}/{_roomInfo.MaxPlayers})";
                }
            }
        }

        private void Awake()
        {
            _roomNameText = GetComponentInChildren<TextMeshProUGUI>();
            _joinButton = GetComponent<Button>();

            if (_joinButton != null)
            {
                _joinButton.onClick.AddListener(OnJoinButtonClick);
            }
        }

        private void OnJoinButtonClick()
        {
            if (_roomInfo == null)
            {
                Debug.LogWarning("방 정보가 아직 설정되지 않았습니다.");
                return;
            }

            GameEvents.RaiseOnJoinRoomRequest(_roomInfo.Name);
        }

        private void OnDestroy()
        {
            if (_joinButton != null)
            {
                _joinButton.onClick.RemoveListener(OnJoinButtonClick);
            }
        }
    }
}
