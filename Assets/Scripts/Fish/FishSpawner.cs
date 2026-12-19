using System.Collections.Generic;
using UnityEngine;

namespace FishPudding.Fish
{
    /// <summary>
    /// 在鱼塘水域范围内按间隔生成鱼，并限制同时存在的最大数量。
    /// 每条鱼由“逻辑根节点（FishAgent）+ 外观预制体子节点”组成，便于替换外观模型。
    /// </summary>
    public sealed class FishSpawner : MonoBehaviour
    {
        [Header("Fish Types")]
        [SerializeField] private FishDefinition[] _fishDefinitions;

        [Header("Spawning")]
        [SerializeField, Min(0)] private int _maxFish = 12;
        [SerializeField, Min(0.1f)] private float _spawnInterval = 1.5f;
        [SerializeField, Min(0f)] private float _fishMoveSpeed = 0.8f;

        [Header("Pond Volume")]
        [SerializeField] private Vector3 _pondCenter = new Vector3(0f, -1f, 0f);
        [SerializeField] private Vector3 _pondSize = new Vector3(27f, 1.3f, 17f);

        private readonly List<FishAgent> _spawnedFish = new List<FishAgent>();
        private readonly List<FishDefinition> _validDefinitions = new List<FishDefinition>();
        private float _spawnTimer;

        /// <summary>当前已生成的鱼数量（包含等待销毁清理的对象）。</summary>
        public int FishCount => _spawnedFish.Count;

        /// <summary>同时存在的鱼数量上限。</summary>
        public int MaxFish => _maxFish;

        private void Awake()
        {
            _validDefinitions.Clear();
            if (_fishDefinitions != null)
            {
                foreach (FishDefinition definition in _fishDefinitions)
                {
                    if (definition != null && definition.ViewPrefab != null)
                    {
                        _validDefinitions.Add(definition);
                    }
                }
            }

            if (_validDefinitions.Count == 0)
            {
                Debug.LogWarning($"[{nameof(FishSpawner)}] No valid fish definitions assigned; no fish will spawn.", this);
            }
        }

        private void Start()
        {
            _spawnTimer = 0f;
            if (_maxFish > 0)
            {
                SpawnFish();
            }
        }

        private void Update()
        {
            PruneDestroyedFish();

            if (_validDefinitions.Count == 0 || _maxFish <= 0 || _spawnedFish.Count >= _maxFish)
            {
                return;
            }

            _spawnTimer += Time.deltaTime;
            if (_spawnTimer < _spawnInterval)
            {
                return;
            }

            _spawnTimer = 0f;
            SpawnFish();
        }

        /// <summary>捕获当前鱼群与刷新计时，用于存档。</summary>
        public FishSpawnerState CaptureState()
        {
            var state = new FishSpawnerState
            {
                SpawnTimer = _spawnTimer
            };

            for (int i = 0; i < _spawnedFish.Count; i++)
            {
                FishAgent fish = _spawnedFish[i];
                if (fish != null)
                {
                    state.Fish.Add(fish.CaptureState());
                }
            }

            return state;
        }

        /// <summary>用存档状态替换当前鱼群，并恢复刷新计时；最多恢复到配置的数量上限。</summary>
        public void RestoreState(FishSpawnerState state)
        {
            PruneDestroyedFish();
            ClearFish();

            _spawnTimer = state != null ? Mathf.Max(0f, state.SpawnTimer) : 0f;

            if (state == null || state.Fish == null || _validDefinitions.Count == 0 || _maxFish <= 0)
            {
                return;
            }

            for (int i = 0; i < state.Fish.Count && _spawnedFish.Count < _maxFish; i++)
            {
                FishSpawnState fishState = state.Fish[i];
                FishDefinition definition = FindDefinition(fishState.DefinitionId);
                if (definition == null)
                {
                    Debug.LogWarning(
                        $"[{nameof(FishSpawner)}] Saved fish type '{fishState.DefinitionId}' was not found; skipping.",
                        this);
                    continue;
                }

                SpawnFish(definition, fishState);
            }
        }

        private FishDefinition FindDefinition(string definitionId)
        {
            if (string.IsNullOrEmpty(definitionId))
            {
                return null;
            }

            for (int i = 0; i < _validDefinitions.Count; i++)
            {
                FishDefinition definition = _validDefinitions[i];
                if (definition != null && definition.name == definitionId)
                {
                    return definition;
                }
            }

            return null;
        }

        private void ClearFish()
        {
            for (int i = _spawnedFish.Count - 1; i >= 0; i--)
            {
                FishAgent fish = _spawnedFish[i];
                if (fish == null)
                {
                    continue;
                }

                fish.gameObject.SetActive(false);
                Destroy(fish.gameObject);
            }

            _spawnedFish.Clear();
        }

        private void SpawnFish()
        {
            if (_validDefinitions.Count == 0 || _spawnedFish.Count >= _maxFish)
            {
                return;
            }

            FishDefinition definition = _validDefinitions[Random.Range(0, _validDefinitions.Count)];
            SpawnFish(definition, null);
        }

        private void SpawnFish(FishDefinition definition, FishSpawnState? savedState)
        {
            if (definition == null || _spawnedFish.Count >= _maxFish)
            {
                return;
            }

            var fishRoot = new GameObject("Fish_" + definition.name);
            fishRoot.transform.SetParent(transform, false);

            FishAgent agent = fishRoot.AddComponent<FishAgent>();
            GameObject view = Instantiate(definition.ViewPrefab, fishRoot.transform, false);
            view.name = definition.ViewPrefab.name;
            agent.Initialize(_pondCenter, _pondSize, _fishMoveSpeed, definition.name);

            if (savedState.HasValue)
            {
                agent.ApplyState(savedState.Value);
            }

            _spawnedFish.Add(agent);
        }

        private void PruneDestroyedFish()
        {
            for (int i = _spawnedFish.Count - 1; i >= 0; i--)
            {
                if (_spawnedFish[i] == null)
                {
                    _spawnedFish.RemoveAt(i);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.25f);
            Gizmos.DrawCube(_pondCenter, _pondSize);
        }
    }
}
