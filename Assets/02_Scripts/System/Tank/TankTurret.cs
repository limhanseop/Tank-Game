using UnityEngine;

namespace TankAttack
{
    public class TankTurret : MonoBehaviour
    {
        [SerializeField] private Transform _turretTr;
        [SerializeField] private Transform _cannonTr;
        [SerializeField] private LayerMask _enemyLayer;
        
        private TankData _tankData;
        private InputManager _inputManager;
        private UIManager _uiManager;

        private Camera _mainCamera;
        // 타겟 조준이후 흘러간 누적 시간
        private float recenterPassedTime;
        
        private float _cannonAngle;
        
        public void Init(Tank tank, UIManager uiManager)
        {
            if (!tank.IsMine)
            {
                this.enabled = false;
                return;
            }
            
            _tankData = tank.TankData;
            _inputManager = tank.Input;
            _uiManager = uiManager;
            
            _mainCamera = Camera.main;
            
            _inputManager.OnScrollInput += ScrollInput;
        }

        #region Unity Callbacks
        
        private void Update()
        {
            DetectTarget();
            RotateCannon();
        }
        
        #endregion

        #region TurretRotate

        private void DetectTarget()
        {
            Vector2 screenPoint = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            //Ray 생성
            Ray ray = _mainCamera.ScreenPointToRay(screenPoint);
            Debug.DrawRay(ray.origin, ray.direction * 100.0f, Color.green);

            if (Physics.Raycast(ray, out RaycastHit hit, _tankData.maxDistance, _enemyLayer))
            {
                // 타겟 검출 되었을 때
                _uiManager.SetDetectTarget(true);
                _uiManager.SetTargetDistance(Vector3.Distance(hit.point, transform.position));
                
                // 타겟 방향으로 터렛 회전
                RotateTurret(hit.point);
                recenterPassedTime = 0.0f;
            }
            else
            {
                _uiManager.SetDetectTarget(false);
                _uiManager.SetTargetDistance(0);
                
                // 일정시간 Delay 후 포신을 중앙으로 회전
                recenterPassedTime += Time.deltaTime;
                if (recenterPassedTime > _tankData.recenterDelayTime)
                {
                    RotateTurret(transform.position + transform.forward * 10.0f);
                }
            }
        }

        private void RotateTurret(Vector3 point)
        {
            // 타겟을 터렛 기준의 로컬 좌표계로 변환
            Vector3 targetDir = _turretTr.InverseTransformPoint(point);
            // Atan2(x, z)
            float angleY = Mathf.Atan2(targetDir.x, targetDir.z) * Mathf.Rad2Deg;
            
            // 터렛 회전
            _turretTr.Rotate(Vector3.up * angleY * _tankData.turretRotateSpeed * Time.deltaTime);
        }
        #endregion
        
        #region CannonRotate
        
        private void ScrollInput(Vector2 scroll)
        {
            _cannonAngle = scroll.y;
        }

        private void RotateCannon()
        {
            // _cannonTr.Rotate(Vector3.right * _cannonAngle * _tankData.cannonRotateSpeed * Time.deltaTime);
            // Debug.Log(_cannonTr.localEulerAngles.x);
            float xAngle = _cannonTr.localEulerAngles.x;
            xAngle = (xAngle > 180) ? xAngle - 360 : xAngle;

            xAngle += _cannonAngle;
            
            xAngle = Mathf.Clamp(xAngle, _tankData.upwardsLimitAngle, _tankData.downwardsLimitAngle);
            var targetAngle = Quaternion.Euler(xAngle, _cannonTr.localEulerAngles.y, _cannonTr.localEulerAngles.z);
            _cannonTr.localRotation = Quaternion.Slerp(_cannonTr.localRotation, targetAngle, _tankData.cannonRotateSpeed * Time.deltaTime);
                    
        }
        #endregion
    }
}

/*
 * Mathf.Atan2(x, z)
 * 
 */
