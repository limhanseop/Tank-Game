using Photon.Pun;
using UnityEngine;

namespace TankAttack
{
    public class TankMovement : MonoBehaviour, IPunObservable
    {
        private TankData _tankData;
        private InputManager _inputManager;
        private bool _isMine;

        private float h, v;
        private Rigidbody _rb;

        private Vector2 _moveInput;
        private Vector2 _smoothMoveInput;
        private Vector2 _currentVelocity;

        private Vector3 _networkPosition;
        private Quaternion _networkRotation;

        private void OnEnable()
        {
            RegisterInputEvent();
        }

        private void OnDisable()
        {
            if (_inputManager != null)
            {
                _inputManager.OnMoveInput -= Move;
            }
        }

        private void FixedUpdate()
        {
            if (!_isMine) return;

            Vector3 moveVelocity = transform.forward * _tankData.moveSpeed * v;
            moveVelocity.y = _rb.linearVelocity.y - 10.0f * Time.fixedDeltaTime;
            _rb.linearVelocity = moveVelocity;

            Quaternion rot = Quaternion.Euler(0f, h * _tankData.turnSpeed * Time.fixedDeltaTime, 0f);
            _rb.MoveRotation(_rb.rotation * rot);

            AudioManager.Instance.UpdateEnginePitch(Mathf.Abs(v));
        }

        private void Update()
        {
            if (_isMine)
            {
                SmoothMoveInput();
            }
            else
            {
                if ((_networkPosition - transform.position).sqrMagnitude > 3.0f * 3.0f)
                {
                    transform.position = _networkPosition;
                    transform.rotation = _networkRotation;
                }
                else
                {
                    transform.position = Vector3.Lerp(transform.position, _networkPosition, Time.deltaTime * 10.0f);
                    transform.rotation = Quaternion.Slerp(transform.rotation, _networkRotation, Time.deltaTime * 10.0f);
                }
            }
        }

        public void Init(Tank tank)
        {
            _tankData = tank.TankData;
            _inputManager = tank.Input;
            _isMine = tank.IsMine;

            InitTankPhysics();
            RegisterInputEvent();
        }

        private void RegisterInputEvent()
        {
            if (!_isMine || _inputManager == null || !isActiveAndEnabled) return;

            _inputManager.OnMoveInput -= Move;
            _inputManager.OnMoveInput += Move;
        }

        private void InitTankPhysics()
        {
            _rb = GetComponent<Rigidbody>();

            if (!_isMine)
            {
                _rb.isKinematic = true;
            }
        }

        private void Move(Vector2 moveInput)
        {
            _moveInput = moveInput;
        }

        private void SmoothMoveInput()
        {
            _smoothMoveInput =
                Vector2.SmoothDamp(_smoothMoveInput, _moveInput, ref _currentVelocity, _tankData.smoothTime);

            h = _smoothMoveInput.x;
            v = _smoothMoveInput.y;
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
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
    }
}