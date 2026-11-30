using System;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using Random = UnityEngine.Random;


public class PhotonManager : MonoBehaviourPunCallbacks
{
    [SerializeField] private string _gameVersion = "1.0";
    [SerializeField] private string _nickName = "Calamitas720";
    [SerializeField] private byte _maxPlayers = 20;

    private const string TankPrefabName = "Tank";
    private void Awake()
    {
        PhotonNetwork.GameVersion = _gameVersion;
        PhotonNetwork.NickName = _nickName;
        PhotonNetwork.AutomaticallySyncScene = true;   
    }

    private void Start()
    {
        
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("포톤 서버에 접속 되었습니다");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("로비에 입장 완료");
        PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log($"룸 입장 실패{returnCode}:{message}");

        RoomOptions ro = new RoomOptions()
        {
            IsOpen = true,
            IsVisible = true,
            MaxPlayers = _maxPlayers
        };
        PhotonNetwork.CreateRoom($"Room_{Random.Range(0, 1000):0000}",ro);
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
        
        Vector3 pos = new Vector3(Random.Range(-100f, 100f), 100f , Random.Range(-100f, 100f));
        PhotonNetwork.Instantiate(TankPrefabName, pos, Quaternion.identity);
    }
}
