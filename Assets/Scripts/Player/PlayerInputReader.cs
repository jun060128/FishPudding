using UnityEngine;
using UnityEngine.InputSystem;

namespace FishPudding.Player
{
    /// <summary>
    /// 玩家输入适配层：从 InputActions 资产读取移动、视角与上升输入。
    /// 其它模块只读取 <see cref="MoveAxis"/> / <see cref="LookDelta"/> / <see cref="AscendAxis"/>，
    /// 不直接接触 Input System。启用/禁用该组件即可开关玩家输入（禁用时输出归零）。
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private const string GameplayMapName = "Player";
        private const string MoveActionName = "Move";
        private const string LookActionName = "Look";
        private const string AscendActionName = "Ascend";

        [Header("Input")]
        [SerializeField] private InputActionAsset _actions;

        private InputAction _moveAction;
        private InputAction _lookAction;
        private InputAction _ascendAction;

        /// <summary>移动输入：x = 左右，y = 前后（-1..1）。</summary>
        public Vector2 MoveAxis { get; private set; }

        /// <summary>视角输入增量（鼠标像素 / 摇杆量）。</summary>
        public Vector2 LookDelta { get; private set; }

        /// <summary>垂直上升输入（0..1）。对应 InputActions 的 Player/Ascend（Space）。</summary>
        public float AscendAxis { get; private set; }

        private void Awake()
        {
            if (_actions == null)
            {
                Debug.LogError($"[{nameof(PlayerInputReader)}] Input actions asset is not assigned.", this);
                return;
            }

            InputActionMap map = _actions.FindActionMap(GameplayMapName, throwIfNotFound: false);
            _moveAction = map?.FindAction(MoveActionName, throwIfNotFound: false);
            _lookAction = map?.FindAction(LookActionName, throwIfNotFound: false);
            _ascendAction = map?.FindAction(AscendActionName, throwIfNotFound: false);

            if (_moveAction == null || _lookAction == null || _ascendAction == null)
            {
                Debug.LogError(
                    $"[{nameof(PlayerInputReader)}] Actions '{GameplayMapName}/{MoveActionName}', " +
                    $"'{GameplayMapName}/{LookActionName}' and '{GameplayMapName}/{AscendActionName}' " +
                    "must exist in the input actions asset.",
                    this);
            }
        }

        private void OnEnable()
        {
            _moveAction?.Enable();
            _lookAction?.Enable();
            _ascendAction?.Enable();
        }

        private void OnDisable()
        {
            _moveAction?.Disable();
            _lookAction?.Disable();
            _ascendAction?.Disable();

            MoveAxis = Vector2.zero;
            LookDelta = Vector2.zero;
            AscendAxis = 0f;
        }

        private void Update()
        {
            MoveAxis = _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
            LookDelta = _lookAction != null ? _lookAction.ReadValue<Vector2>() : Vector2.zero;
            AscendAxis = _ascendAction != null ? _ascendAction.ReadValue<float>() : 0f;
        }
    }
}
