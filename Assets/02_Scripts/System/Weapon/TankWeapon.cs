using System.Collections;
using Photon.Pun;
using UnityEngine;
using Unity.Cinemachine;

/*
 * RPC (Remote Procedure Call)
 * 다른 PC에 있는 함수를 호출
 */
namespace TankAttack
{
    public class TankWeapon : MonoBehaviourPun
    {
        [SerializeField] private Transform _firePos;
    
        private TankData _tankData;
        private InputManager _inputManager;
        private bool _isMine;
        
        private bool _isReloading = false;
        private float _lastFireTime;

        private CinemachineImpulseSource _impulseSource;
        private Rigidbody _rb;

        public void Init(Tank tank)
        {
            _tankData = tank.TankData;
            _inputManager = tank.Input;
            _isMine = tank.IsMine;
            _impulseSource = GetComponent<CinemachineImpulseSource>();
            _rb = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            if (!_isMine) return;
            _inputManager.OnFireInput += FireAction;
        }

        private void OnDisable()
        {
            if (!_isMine) return;
            _inputManager.OnFireInput -= FireAction;
        }

        // RPC 호출
        private void FireAction()
        {
            if (_isMine && !_isReloading)
            {
                photonView.RPC(nameof(Fire), RpcTarget.AllViaServer, photonView.OwnerActorNr);
                
                AudioManager.Instance.PlayFireSfx();
                
                _impulseSource.GenerateImpulse(Random.Range(0.8f, 1.2f));
                _rb.AddForceAtPosition(Vector3.up * 8000f, transform.position + (transform.forward * 7.0f), ForceMode.Impulse);
            };

            // Fire(); // 로컬 메서드를 호출
            // 다른 네트워크 유저의 Fire 호출
            
        }
        
        [PunRPC]
        private void Fire(int actorNumber)
        {
            GameObject cannon = Instantiate(_tankData.cannonPrefab, _firePos.position, _firePos.rotation);
            cannon.GetComponent<Cannon>().Init(_tankData, actorNumber, _isMine);
            if (_isMine) StartCoroutine(Reload());
        }

        private IEnumerator Reload()
        {
            _isReloading = true;
            _lastFireTime = Time.time;
            
            UIManager.Instance.UpdateReloadBar(0.0f);

            while (_tankData.reloadTime > Time.time - _lastFireTime)
            {
                UIManager.Instance.UpdateReloadBar((Time.time - _lastFireTime)/_tankData.reloadTime);
                yield return null;
            }
            _isReloading = false;
        }
    }
}
