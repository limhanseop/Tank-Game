using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TankAttack
{
    public class InputManager : MonoBehaviour
    {
        // InputSystem Action 변수
        [SerializeField] private InputActionProperty moveAction;
        [SerializeField] private InputActionProperty fireAction;
        [SerializeField] private InputActionProperty scrollAction;

        public static InputManager Instance { get; private set; }

        // 이벤트 정의 (이동/회전, 발사, 스크롤)
        public event Action<Vector2> OnMoveInput;
        public event Action<Vector2> OnScrollInput;
        public event Action OnFireInput;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(this);
            }
        }

        private void OnEnable()
        {
            if (moveAction.action != null)
            {
                moveAction.action.Enable();
                moveAction.action.performed += OnTankMove;
                moveAction.action.canceled += OnTankMove;
            }

            if (scrollAction.action != null)
            {
                scrollAction.action.Enable();
                scrollAction.action.performed += OnScroll;
                scrollAction.action.canceled += OnScroll;
            }

            if (fireAction.action != null)
            {
                fireAction.action.Enable();
                fireAction.action.performed += OnFire;
            }
        }

        private void OnDisable()
        {
            if (moveAction.action != null)
            {
                moveAction.action.performed -= OnTankMove;
                moveAction.action.canceled -= OnTankMove;
                moveAction.action.Disable();
            }

            if (scrollAction.action != null)
            {
                scrollAction.action.performed -= OnScroll;
                scrollAction.action.canceled -= OnScroll;
                scrollAction.action.Disable();
            }

            if (fireAction.action != null)
            {
                fireAction.action.performed -= OnFire;
                fireAction.action.Disable();
            }

            OnMoveInput?.Invoke(Vector2.zero);
        }

        // InputAction 연결이 잘못되어 있어도 키보드 이동이 가능하도록 직접 입력 처리
        private void Update()
        {
            if (Keyboard.current == null) return;

            Vector2 input = Vector2.zero;

            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                input.y += 1;

            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                input.y -= 1;

            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                input.x -= 1;

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                input.x += 1;

            OnMoveInput?.Invoke(Vector2.ClampMagnitude(input, 1f));
        }

        private void OnFire(InputAction.CallbackContext ctx)
        {
            OnFireInput?.Invoke();
        }

        private void OnScroll(InputAction.CallbackContext ctx)
        {
            if (ctx.phase == InputActionPhase.Performed)
            {
                OnScrollInput?.Invoke(ctx.ReadValue<Vector2>());
            }
            else if (ctx.phase == InputActionPhase.Canceled)
            {
                OnScrollInput?.Invoke(Vector2.zero);
            }
        }

        private void OnTankMove(InputAction.CallbackContext ctx)
        {
            if (ctx.phase == InputActionPhase.Canceled)
            {
                OnMoveInput?.Invoke(Vector2.zero);
                return;
            }

            OnMoveInput?.Invoke(ctx.ReadValue<Vector2>());
        }
    }
}