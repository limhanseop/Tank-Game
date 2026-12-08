using System;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TankAttack;
using TMPro;
using Random = UnityEngine.Random;

public class PhotonManager : MonoBehaviourPunCallbacks
{
    [SerializeField] private string _gameVersion = "1.0";
    [SerializeField] private byte _maxPlayers = 20;
    [SerializeField] private GameObject _roomPrefab;
    [SerializeField] private Transform _parentTr;
    [SerializeField] private TextMeshProUGUI _playerListText;
    
    private const string TankPrefabName = "Tank";
    
    private Dictionary<string, GameObject> _roomDict = new Dictionary<string, GameObject>();

    private void Awake()
    {
        PhotonNetwork.GameVersion = _gameVersion;
        // 방장이 새로운 씬을 로딩하면 해당 룸에 있는 모든 클라이언트가 자동으로 해당 씬이 로딩
        PhotonNetwork.AutomaticallySyncScene = true;
        
        GameEvents.OnLoginRequest += HandleLoginRequest;
        GameEvents.OnCreateRoomRequest += HandheCreateRoomRequest;
        GameEvents.OnJoinRoomRequest += HandleJoinRoomRequest;
    }

    private void OnDestroy()
    {
        GameEvents.OnLoginRequest -= HandleLoginRequest;
        GameEvents.OnCreateRoomRequest -= HandheCreateRoomRequest;
        GameEvents.OnJoinRoomRequest -= HandleJoinRoomRequest;
    }

    private void DisplayPlayerList()
    {
        var players = PhotonNetwork.CurrentRoom.Players;
        
        foreach (var player in players)
        {
            _playerListText.text = $"{player.Value.NickName}\n";
        }
    }

    private void HandleJoinRoomRequest(string roomName)
    {
        if (string.IsNullOrWhiteSpace(roomName))
        {
            Debug.LogWarning("입장할 방 이름이 비어 있습니다.");
            return;
        }

        if (!PhotonNetwork.IsConnectedAndReady)
        {
            Debug.LogWarning("Photon 서버 연결이 준비되지 않았습니다.");
            return;
        }

        if (TankAttack.Lobby.UIManager.Instance != null)
        {
            PhotonNetwork.NickName = TankAttack.Lobby.UIManager.Instance.GetValidNickName();
        }

        Debug.Log($"방 입장 요청: {roomName}");
        PhotonNetwork.JoinRoom(roomName);
    }

    private void HandheCreateRoomRequest(string nickName, string roomName)
    {
        PhotonNetwork.NickName = nickName;

        var ro = new RoomOptions()
        {
            IsOpen = true,
            IsVisible = true,
            MaxPlayers = _maxPlayers
        };
        PhotonNetwork.CreateRoom(roomName, ro);
    }

    private void HandleLoginRequest(string nickName)
    {
        PhotonNetwork.NickName = nickName;
        PhotonNetwork.JoinRandomRoom();
    }

    private void Start()
    {
        // 포톤 서버에 접속 요청
        PhotonNetwork.ConnectUsingSettings();
    }

    #region Photon Callbacks
    public override void OnConnectedToMaster()
    {
        Debug.Log("포톤 서버에 접속 되었습니다.");
        
        // 로비 입장 요청 : 로비에 입장해야지만 룸 목록을 받아올 수 있다.
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("로비에 입장 완료");
        // 미리 생성된 방에 랜덤하게 입장 요청
        // PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log($"방 입장 실패: {message}");
        
        // 방 생성
        // 룸 옵션 설정
        RoomOptions ro = new RoomOptions()
        {
            IsOpen = true,
            IsVisible = true,
            MaxPlayers = _maxPlayers
        };

        PhotonNetwork.CreateRoom($"Room_{Random.Range(0, 1000):0000}", ro);
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogError($"방 입장 실패 ({returnCode}): {message}");
    }

    public override void OnCreatedRoom()
    {
        Debug.Log("룸 생성 완료");
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("룸 입장 완료");
        Debug.Log(PhotonNetwork.CurrentRoom.Name);
        Debug.Log(PhotonNetwork.CurrentRoom.PlayerCount);
        
        // 생성할 위치 좌표
        // Vector3 pos = new Vector3(Random.Range(-100f, 100f), 10.0f, Random.Range(-100f, 100f));
        // // 네트워크 탱크 생성
        // PhotonNetwork.Instantiate(TankPrefabName, pos, Quaternion.identity);
        // if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.LoadLevel("BattleField");
        }
    }

    
    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (var room in roomList)
        {
            // 사라진 룸 제거
            if (room.RemovedFromList)
            {
                if (_roomDict.TryGetValue(room.Name, out var tempRoom))
                {
                    Destroy(tempRoom);
                    _roomDict.Remove(room.Name);
                }
                continue;
            }

            // 새로 생성된 룸일 경우
            if (_roomDict.ContainsKey(room.Name) == false)
            {
                var _room = Instantiate(_roomPrefab, _parentTr);
                _room.name = $"ROOM_{room.Name}";
                _room.GetComponent<RoomData>().RoomInfo = room;

                _roomDict[room.Name] = _room;
            }
            else
            {
                // 기존 룸 정보 갱신
                if (_roomDict.TryGetValue(room.Name, out var tempRoom))
                {
                    tempRoom.GetComponent<RoomData>().RoomInfo = room;
                }
            }
        }
    }


    #endregion
}