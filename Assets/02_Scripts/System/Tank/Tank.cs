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
    
        // 컴포넌트 선언
        private InputManager _inputManager;
        private TankMovement _movement;
        private TankTurret _turret;
        private TankWeapon _weapon;
        private TankHealth _health;
        private TankHUD _hud;
    
        // 프로퍼티 선언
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
            // Awake 실행 순서에 따라 Instance가 아직 설정되지 않았을 수 있으므로 씬에서 직접 검색
            _inputManager = InputManager.Instance != null
                ? InputManager.Instance
                : FindAnyObjectByType<InputManager>();

            if (_inputManager == null)
            {
                Debug.LogError("InputManager를 씬에서 찾을 수 없습니다. Tank 이동 입력을 연결할 수 없습니다.");
            }

            // 시네머신 카메라 설정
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

            // Local Player NickName 설정
            UIManager.Instance.SetLocalPlayerNickName(photonView.Owner.NickName);

            // 엔진음 시작
            AudioManager.Instance.StartEngineSound();
        }

        private void InitTankIdentity()
        {
            // 탱크 이름 설정
            this.gameObject.name =
                $"Tank {photonView.Owner.NickName} [{photonView.Owner.ActorNumber}] IsMine: {IsMine}";
            // 탱크 Layer 설정
            gameObject.layer = IsMine ? 10 : LayerMask.NameToLayer("ENEMY");
        }
        
        private void InitComponents()
        {
            _movement = GetComponent<TankMovement>();
            _turret = GetComponent<TankTurret>();
            _weapon = GetComponent<TankWeapon>();
            _health = GetComponent<TankHealth>();
            _hud = GetComponent<TankHUD>();

            // 컴포넌트 초기화
            // Dependence Injection Method
            _movement.Init(this);
            _turret.Init(this, UIManager.Instance);
            _weapon.Init(this);
            _health.Init(this);
            _hud.Init(this, photonView.Owner.NickName, _health);
        }
    }
}