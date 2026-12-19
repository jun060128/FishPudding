using UnityEngine;

namespace FishPudding.Player
{
    /// <summary>
    /// 第一人称自由移动：WASD 沿相机视线方向移动（视角朝天时 W 即向上），Space 额外垂直上升。
    /// 当前阶段无重力、无碰撞。
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class PlayerMovementController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInputReader _input;
        [Tooltip("移动参考的视角节点，通常为主相机。")]
        [SerializeField] private Transform _viewTransform;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float _moveSpeed = 8f;

        private void Reset()
        {
            _input = GetComponent<PlayerInputReader>();

            if (_viewTransform == null && Camera.main != null)
            {
                _viewTransform = Camera.main.transform;
            }
        }

        private void Awake()
        {
            if (_input == null)
            {
                _input = GetComponent<PlayerInputReader>();
            }

            if (_viewTransform == null)
            {
                _viewTransform = Camera.main != null ? Camera.main.transform : transform;
            }
        }

        private void Update()
        {
            if (_input == null)
            {
                return;
            }

            Vector2 axis = _input.MoveAxis;
            float ascend = _input.AscendAxis;
            if (axis.sqrMagnitude < 0.0001f && ascend < 0.0001f)
            {
                return;
            }

            // 视线前向包含相机俯仰：视角朝上时 W 会向上飞；Space 始终沿世界正上方。
            Vector3 direction = _viewTransform.forward * axis.y
                                + _viewTransform.right * axis.x
                                + Vector3.up * ascend;
            if (direction.sqrMagnitude > 1f)
            {
                direction.Normalize();
            }

            transform.position += direction * (_moveSpeed * Time.deltaTime);
        }
    }
}
