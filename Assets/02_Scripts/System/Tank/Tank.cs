/*
 * - TankMovement
 * - TankTurret
 * - TankWeapon
 * - TankHealth
 */

using System;
using Photon.Pun;
using Unity.Cinemachine;
using UnityEngine;

namespace TankAttack
{
    public class Tank : MonoBehaviourPun
    {
        [SerializeField] private TankData _tankData;

        private InputManager _inputManager;
        private TankMovement _movement;
        private TankTurret _turret;
        private TankWeapon _weapon;
        private TankHealth _health;
        private TankHUD _hud;

        public TankData TankData => _tankData;
        public InputManager Input => _inputManager;
        public bool IsMine => photonView.IsMine;

        private void Awake()
        {
            if (IsMine) InitLocalPlayer();
            InitComponents();
            InitTankIdentity();
        }

        private void OnApplicationQuit()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void InitLocalPlayer()
        {
            _inputManager = InputManager.Instance != null
                ? InputManager.Instance
                : FindAnyObjectByType<InputManager>();

            if (_inputManager == null)
            {
                Debug.LogError("InputManager를 씬에서 찾을 수 없습니다. Tank 이동 입력을 연결할 수 없습니다.");
            }

            CinemachineCamera cinemachineCamera = FindAnyObjectByType<CinemachineCamera>();
            if (cinemachineCamera != null)
            {
                cinemachineCamera.Follow = transform;
            }
            else
            {
                Debug.LogError("CinemachineCamera를 씬에서 찾을 수 없습니다.");
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (UIManager.Instance != null)
            {
                UIManager.Instance.SetLocalPlayerNickName(photonView.Owner.NickName);
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StartEngineSound();
            }

            if (GameManager.Instance != null)
            {
                string msg = $"<color=#00ff00>[{PhotonNetwork.NickName}]</color>님이 입장했습니다.";
                GameManager.Instance.SendMessageByRPC(msg);
            }
        }

        private void InitTankIdentity()
        {
            gameObject.name =
                $"Tank {photonView.Owner.NickName} [{photonView.Owner.ActorNumber}] IsMine: {IsMine}";
            gameObject.layer = IsMine ? 10 : LayerMask.NameToLayer("ENEMY");
        }

        private void InitComponents()
        {
            _movement = GetComponent<TankMovement>();
            _turret = GetComponent<TankTurret>();
            _weapon = GetComponent<TankWeapon>();
            _health = GetComponent<TankHealth>();
            _hud = GetComponent<TankHUD>();

            _movement.Init(this);
            _turret.Init(this, UIManager.Instance);
            _weapon.Init(this);
            _health.Init(this);

            if (_hud != null)
            {
                _hud.Init(this, photonView.Owner.NickName, _health);
            }
        }
    }
}