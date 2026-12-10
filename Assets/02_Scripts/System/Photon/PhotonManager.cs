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
        if (_playerListText == null || !PhotonNetwork.InRoom) return;

        string playerList = "";

        foreach (var player in PhotonNetwork.PlayerList)
        {
            string color = player.IsMasterClient ? "#ff0000" : "#00ff00";
            playerList += $"<color={color}>{player.NickName}</color>\n";
        }

        _playerListText.text = playerList;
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
        if (PhotonNetwork.IsConnected) return;

        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("포톤 서버에 접속 되었습니다.");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("로비에 입장 완료");
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log($"방 입장 실패: {message}");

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

        DisplayPlayerList();
        PhotonNetwork.LoadLevel("BattleField");
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        DisplayPlayerList();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        DisplayPlayerList();
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (var room in roomList)
        {
            if (room.RemovedFromList)
            {
                if (_roomDict.TryGetValue(room.Name, out var tempRoom))
                {
                    Destroy(tempRoom);
                    _roomDict.Remove(room.Name);
                }

                continue;
            }

            if (!_roomDict.ContainsKey(room.Name))
            {
                var roomObject = Instantiate(_roomPrefab, _parentTr);
                roomObject.name = $"ROOM_{room.Name}";
                roomObject.GetComponent<RoomData>().RoomInfo = room;
                _roomDict[room.Name] = roomObject;
            }
            else if (_roomDict.TryGetValue(room.Name, out var existingRoom))
            {
                existingRoom.GetComponent<RoomData>().RoomInfo = room;
            }
        }
    }
}