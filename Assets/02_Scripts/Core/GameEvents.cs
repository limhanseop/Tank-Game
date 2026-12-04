using System;

namespace TankAttack
{
    public static class GameEvents
    {
        public static event Action<string> OnLoginRequest;
        public static event Action<string, string> OnCreateRoomRequest;
        public static event Action<string> OnJoinRoomRequest;
        
        public static void RaiseOnLoginRequest(string nickName) 
            => OnLoginRequest?.Invoke(nickName);
        public static void RaiseOnCreateRoomRequest(string nickName, string roomName) 
            => OnCreateRoomRequest?.Invoke(nickName, roomName);
        public static void RaiseOnJoinRoomRequest(string roomName)
            => OnJoinRoomRequest?.Invoke(roomName);
    }
}