using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Enemy settings of a biome, with one tier weight list per floor (the last list is reused beyond). Checked in the editor floor by floor.
    /// </summary>
    [CreateAssetMenu(fileName = "BiomeLayersConfig", menuName = "FutharksAdventure/BiomeLayersConfig")]
    public class BiomeLayersConfig : ScriptableObject
    {
        [SerializeField, Range(0, 100)] private int _enemyDensity = 1;
        [SerializeField, Min(1)] private int _entryMinSpawnDistance = 5;
        [SerializeField, Min(0)] private int _floorCompletionPoints = 50;
        [SerializeField] private List<EnemyConfig> _enemyPool;
        [SerializeField] private List<WeightsByTier> _weightsByTierLists;


        public int EnemyDensity => _enemyDensity;
        public int EntryMinSpawnDistance => _entryMinSpawnDistance;
        public int FloorCompletionPoints => _floorCompletionPoints;
        public IReadOnlyList<EnemyConfig> EnemyPool => _enemyPool;
        public IReadOnlyList<WeightsByTier> WeightsByTierLists => _weightsByTierLists;

        private void OnValidate()
        {
            // Floor 1 is always checked: an empty floor list makes the mapper fail
            int floorCount = Math.Max(1, _weightsByTierLists.Count);

            for (int floor = 1; floor <= floorCount; floor++)
                ConfigValidator.TryMap(this, () => this.ToBiomeLayersDto(floor, out _), $"floor {floor}");
        }
    }

    /// <summary>
    /// Weight of each difficulty tier for one floor (index 0 = tier 1).
    /// </summary>
    [Serializable]
    public struct WeightsByTier
    {
        [SerializeField, Min(0)] List<int> _weightsByTierList;

        public List<int> WeightsByTierList => _weightsByTierList;
    }
}
