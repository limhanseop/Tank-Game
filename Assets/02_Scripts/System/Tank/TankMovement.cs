using Photon.Pun;
using UnityEngine;

namespace TankAttack
{
    public class TankMovement : MonoBehaviour, IPunObservable
    {
        private TankData _tankData;
        private InputManager _inputManager;
        private bool _isMine;
        private bool _isSubscribed;

        private float h, v;
        private Rigidbody _rb;

        // 부드러운 이동처리를 위한 변수 Vector2.SmoothDamp
        private Vector2 _moveInput; // 목표값
        private Vector2 _smoothMoveInput; // 현재값
        private Vector2 _currentVelocity; // 내부적으로 사용하는 변수

        // 수신 받는 데이터 저장용 변수
        private Vector3 _networkPosition;
        private Quaternion _networkRotation;

        #region Unity Methods

        private void OnEnable()
        {
            SubscribeInput();
        }

        private void OnDisable()
        {
            UnsubscribeInput();
        }

        private void FixedUpdate()
        {
            if (!_isMine || _tankData == null || _rb == null) return;

            // 전진 후진 벡터
            Vector3 moveVelocity = transform.forward * _tankData.moveSpeed * v;

            // 일정한 힘으로 바닥으로 힘을 가함
            moveVelocity.y = _rb.linearVelocity.y - 10.0f * Time.fixedDeltaTime;
            _rb.linearVelocity = moveVelocity;

            // 회전 처리 로직
            Quaternion rot = Quaternion.Euler(0f, h * _tankData.turnSpeed * Time.fixedDeltaTime, 0f);
            _rb.MoveRotation(_rb.rotation * rot);

            // 엔진 회전음 조절
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.UpdateEnginePitch(Mathf.Abs(v));
            }
        }

        private void Update()
        {
            if (_isMine)
            {
                if (_tankData != null)
                {
                    SmoothMoveInput();
                }
            }
            else
            {
                if ((_networkPosition - transform.position).sqrMagnitude > 3.0f * 3.0f)
                {
                    transform.position = _networkPosition;
                }
                else
                {
                    // 위치 보정 작업
                    transform.position = Vector3.Lerp(transform.position, _networkPosition, Time.deltaTime * 10.0f);
                    transform.rotation = Quaternion.Lerp(transform.rotation, _networkRotation, Time.deltaTime * 10.0f);
                }
            }
        }

        #endregion

        #region User Methods

        // Tank 초기화 메서드 : 각종 컴포넌트 데이터 설정
        public void Init(Tank tank)
        {
            _tankData = tank.TankData;
            _inputManager = tank.Input;
            _isMine = tank.IsMine;

            InitTankPhysics();
            SubscribeInput();
        }

        // 입력 이벤트 구독
        private void SubscribeInput()
        {
            if (!isActiveAndEnabled || !_isMine || _inputManager == null || _isSubscribed)
                return;

            _inputManager.OnMoveInput += Move;
            _isSubscribed = true;
        }

        // 입력 이벤트 해제
        private void UnsubscribeInput()
        {
            if (!_isSubscribed || _inputManager == null)
                return;

            _inputManager.OnMoveInput -= Move;
            _isSubscribed = false;
        }

        // 물리엔진 초기화 메서드
        private void InitTankPhysics()
        {
            _rb = GetComponent<Rigidbody>();
            if (_rb != null && !_isMine)
            {
                // 다른 유저의 탱크인 경우 물리 적용을 하지 않는다.
                _rb.isKinematic = true;
            }
        }

        private void Move(Vector2 moveInput)
        {
            _moveInput = moveInput;
        }

        // 부드러운 입력값 처리
        private void SmoothMoveInput()
        {
            // 입력값 보간
            _smoothMoveInput =
                Vector2.SmoothDamp(_smoothMoveInput, _moveInput, ref _currentVelocity, _tankData.smoothTime);
            h = _smoothMoveInput.x;
            v = _smoothMoveInput.y;
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            // photonView.IsMine == true 인 경우 (내 탱크의 위치와 회전값을 송신)
            if (stream.IsWriting)
            {
                stream.SendNext(transform.position);
                stream.SendNext(transform.rotation);
            }
            else
            {
                _networkPosition = (Vector3)stream.ReceiveNext();
                _networkRotation = (Quaternion)stream.ReceiveNext();
            }
        }

        #endregion
    }
}