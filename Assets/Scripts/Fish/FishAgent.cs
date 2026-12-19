using UnityEngine;

namespace FishPudding.Fish
{
    /// <summary>
    /// 单条鱼在鱼塘水域范围内的简单游动行为。
    /// 由 FishSpawner 生成时调用 Initialize 注入活动范围与速度；只负责自身移动。
    /// </summary>
    public sealed class FishAgent : MonoBehaviour
    {
        private const float ArriveDistance = 0.2f;
        private const float RetargetMinSeconds = 3f;
        private const float RetargetMaxSeconds = 7f;
        private const float TurnSharpness = 3f;

        [SerializeField, Min(0f)] private float _moveSpeed = 0.8f;

        private Vector3 _min;
        private Vector3 _max;
        private Vector3 _target;
        private float _retargetTimer;
        private bool _isInitialized;
        private string _definitionId = string.Empty;

        /// <summary>本鱼对应的 FishDefinition 资产名。</summary>
        public string DefinitionId => _definitionId;

        public void Initialize(Vector3 pondCenter, Vector3 pondSize, float moveSpeed, string definitionId)
        {
            Vector3 size = new Vector3(Mathf.Abs(pondSize.x), Mathf.Abs(pondSize.y), Mathf.Abs(pondSize.z));
            _min = pondCenter - size * 0.5f;
            _max = pondCenter + size * 0.5f;
            _moveSpeed = Mathf.Max(0f, moveSpeed);
            _definitionId = definitionId ?? string.Empty;

            transform.position = PickRandomPoint();
            PickNewTarget();
            _isInitialized = true;
        }

        /// <summary>捕获当前状态，用于存档。</summary>
        public FishSpawnState CaptureState()
        {
            return new FishSpawnState
            {
                DefinitionId = _definitionId,
                Position = transform.position,
                Rotation = transform.rotation,
                Target = _target,
                RetargetTimer = _retargetTimer
            };
        }

        /// <summary>恢复存档中的状态；必须先调用 Initialize 注入活动范围。</summary>
        public void ApplyState(FishSpawnState state)
        {
            if (!_isInitialized)
            {
                return;
            }

            transform.position = ClampToBounds(state.Position);
            transform.rotation = state.Rotation;
            _target = ClampToBounds(state.Target);
            _retargetTimer = Mathf.Max(0f, state.RetargetTimer);
        }

        private void Update()
        {
            if (!_isInitialized)
            {
                return;
            }

            Vector3 toTarget = _target - transform.position;
            _retargetTimer -= Time.deltaTime;

            if (toTarget.sqrMagnitude < ArriveDistance * ArriveDistance || _retargetTimer <= 0f)
            {
                PickNewTarget();
                toTarget = _target - transform.position;
            }

            if (toTarget.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Vector3 direction = toTarget.normalized;
            transform.position += direction * (_moveSpeed * Time.deltaTime);

            Vector3 up = Mathf.Abs(direction.y) > 0.95f ? Vector3.forward : Vector3.up;
            Quaternion desiredRotation = Quaternion.LookRotation(direction, up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredRotation,
                1f - Mathf.Exp(-TurnSharpness * Time.deltaTime));
        }

        private void PickNewTarget()
        {
            _target = PickRandomPoint();
            _retargetTimer = Random.Range(RetargetMinSeconds, RetargetMaxSeconds);
        }

        private Vector3 PickRandomPoint()
        {
            return new Vector3(
                Random.Range(_min.x, _max.x),
                Random.Range(_min.y, _max.y),
                Random.Range(_min.z, _max.z));
        }

        private Vector3 ClampToBounds(Vector3 point)
        {
            return new Vector3(
                Mathf.Clamp(point.x, _min.x, _max.x),
                Mathf.Clamp(point.y, _min.y, _max.y),
                Mathf.Clamp(point.z, _min.z, _max.z));
        }
    }
}
