using UnityEngine;

namespace FishPudding.Player
{
    /// <summary>
    /// 第一人称视角：水平旋转作用在玩家根节点，俯仰作用在相机节点。
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class PlayerLookController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private Transform _cameraPivot;

        [Header("Look")]
        [Tooltip("每个输入单位旋转的角度（度）。")]
        [SerializeField, Min(0f)] private float _lookSensitivity = 0.1f;
        [SerializeField, Range(1f, 89f)] private float _maxPitchDegrees = 85f;

        private float _yaw;
        private float _pitch;

        /// <summary>每个输入单位旋转的角度（度）。由设置界面在运行时调整。</summary>
        public float LookSensitivity
        {
            get => _lookSensitivity;
            set => _lookSensitivity = Mathf.Max(0f, value);
        }

        /// <summary>当前水平朝向角（度）。</summary>
        public float Yaw => _yaw;

        /// <summary>当前俯仰欧拉角（度，相机本地 X 轴，正值向下）。</summary>
        public float Pitch => _pitch;

        private void Reset()
        {
            _input = GetComponent<PlayerInputReader>();
        }

        private void Awake()
        {
            if (_input == null)
            {
                _input = GetComponent<PlayerInputReader>();
            }

            _yaw = transform.eulerAngles.y;
            if (_cameraPivot != null)
            {
                _pitch = Mathf.DeltaAngle(0f, _cameraPivot.localEulerAngles.x);
            }
        }

        private void Update()
        {
            if (_input == null || _cameraPivot == null)
            {
                return;
            }

            Vector2 delta = _input.LookDelta;
            if (delta.sqrMagnitude < 0.0001f)
            {
                return;
            }

            _yaw += delta.x * _lookSensitivity;
            _pitch = Mathf.Clamp(_pitch - delta.y * _lookSensitivity, -_maxPitchDegrees, _maxPitchDegrees);

            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            _cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        /// <summary>把视角恢复到存档中的朝向。</summary>
        public void RestoreView(float yaw, float pitch)
        {
            _yaw = yaw;
            _pitch = Mathf.Clamp(pitch, -_maxPitchDegrees, _maxPitchDegrees);
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            if (_cameraPivot != null)
            {
                _cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }
        }
    }
}
