using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankAttack
{
    public class TankHUD : MonoBehaviour
    {
        [SerializeField] private GameObject _hudPrefab;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 10f, 0f);

        private Transform _hudCanvas;
        private Transform _hudInstance;
        private TextMeshProUGUI _nickName;
        private Image _hpBar;
        private Camera _mainCamera;
        private CanvasGroup _canvasGroup;
        private TankHealth _tankHealth;
        private float _maxHp;
        private bool _isDie;

        public void Init(Tank tank, string nickName, TankHealth tankHealth)
        {
            if (tank.IsMine)
            {
                enabled = false;
                return;
            }

            if (_hudPrefab == null)
            {
                Debug.LogWarning("TankHUD의 _hudPrefab이 연결되지 않았습니다. RemotePlayer HP 프리팹을 연결해야 합니다.");
                enabled = false;
                return;
            }

            GameObject canvas = GameObject.Find("Canvas");
            _mainCamera = Camera.main;

            if (canvas == null || _mainCamera == null)
            {
                Debug.LogWarning("TankHUD: Canvas 또는 MainCamera를 찾을 수 없습니다.");
                enabled = false;
                return;
            }

            _tankHealth = tankHealth;
            _maxHp = tank.TankData.maxHp;

            _hudCanvas = canvas.transform;
            _hudInstance = Instantiate(_hudPrefab, _hudCanvas).transform;
            _canvasGroup = _hudInstance.GetComponent<CanvasGroup>();

            Transform baseTransform = _hudInstance.Find("Base");
            if (baseTransform == null)
            {
                Debug.LogWarning("TankHUD 프리팹에 Base 오브젝트가 없습니다.");
                Destroy(_hudInstance.gameObject);
                _hudInstance = null;
                enabled = false;
                return;
            }

            Transform hpBarTransform = baseTransform.Find("Hpbar - FG");
            Transform nickNameTransform = baseTransform.Find("NickName");

            if (hpBarTransform == null || nickNameTransform == null || _canvasGroup == null)
            {
                Debug.LogWarning("TankHUD 프리팹의 UI 구성 요소가 올바르지 않습니다.");
                Destroy(_hudInstance.gameObject);
                _hudInstance = null;
                enabled = false;
                return;
            }

            _hpBar = hpBarTransform.GetComponent<Image>();
            _nickName = nickNameTransform.GetComponent<TextMeshProUGUI>();
            _nickName.text = nickName;

            _hudInstance.SetAsFirstSibling();

            if (_tankHealth != null)
            {
                _tankHealth.OnTakeDamage += UpdateHp;
                _tankHealth.OnDie += HideHud;
                _tankHealth.OnRespawn += ShowHud;
            }
        }

        private void UpdateHp(float currHp)
        {
            if (_hpBar != null)
            {
                _hpBar.fillAmount = currHp / _maxHp;
            }
        }

        private void HideHud()
        {
            _isDie = true;
            if (_canvasGroup != null) _canvasGroup.alpha = 0f;
        }

        private void ShowHud()
        {
            _isDie = false;
            if (_canvasGroup != null) _canvasGroup.alpha = 1f;
            if (_hpBar != null) _hpBar.fillAmount = 1f;
        }

        private void LateUpdate()
        {
            if (_isDie || _hudInstance == null || _mainCamera == null) return;

            Vector3 tankPos = transform.position + _offset;
            Vector3 viewPortPos = _mainCamera.WorldToViewportPoint(tankPos);

            bool isInsideView = viewPortPos.z > 0
                                && viewPortPos.x > 0.01f && viewPortPos.x < 0.99f
                                && viewPortPos.y > 0.01f && viewPortPos.y < 0.99f;

            if (isInsideView)
            {
                _canvasGroup.alpha = 1f;
                _hudInstance.position = _mainCamera.WorldToScreenPoint(tankPos);
            }
            else
            {
                _canvasGroup.alpha = 0f;
            }
        }

        private void OnDestroy()
        {
            if (_tankHealth != null)
            {
                _tankHealth.OnTakeDamage -= UpdateHp;
                _tankHealth.OnDie -= HideHud;
                _tankHealth.OnRespawn -= ShowHud;
            }

            if (_hudInstance != null)
            {
                Destroy(_hudInstance.gameObject);
            }
        }
    }
}