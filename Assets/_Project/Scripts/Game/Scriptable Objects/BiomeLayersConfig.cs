using FutharksAdventure.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutharksAdventure.Game
{
    [CreateAssetMenu(fileName = "BiomeLayersConfig", menuName = "FutharksAdventure/BiomeLayersConfig")]
    public class BiomeLayersConfig : ScriptableObject
    {
        [SerializeField, Range(0,100)] private int _enemyDensity = 1;
        [SerializeField, Min(1)] private int _entryMinSpawnDistance = 5;
        [SerializeField] private List<EnemyConfig> _enemyPool;
        [SerializeField] private List<FloorTiersWeight> _allFloorsTiersWeightsLists;


        public int EnemyDensity => _enemyDensity;
        public int EntryMinSpawnDistance =>  _entryMinSpawnDistance;
        public IReadOnlyList<EnemyConfig> EnemyPool =>  _enemyPool;
        public IReadOnlyList<FloorTiersWeight> AllFloorsTiersWeightsLists => _allFloorsTiersWeightsLists;

        private void OnValidate()
        {
            // Au moins l'étage 1 est validé : une liste d'étages vide fait échouer le mapper.
            int floorCount = Math.Max(1, _allFloorsTiersWeightsLists.Count);

            for (int floor = 1; floor <= floorCount; floor++)
                ConfigValidator.TryMap(this, () => this.ToBiomeLayersDto(floor, out _), $"étage {floor}");
        }
    }

    [Serializable]
    public struct TierWeightCouple
    {
        [SerializeField, Min(1)] int _difficultyTier;
        [SerializeField, Range(0,100)] int _weight;

        public int DifficultyTier => _difficultyTier;
        public int Weight => _weight;
    }

    [Serializable]
    public struct FloorTiersWeight
    {
        [SerializeField] List<TierWeightCouple> _oneFloorTiersWeightCouples;

        public List<TierWeightCouple> OneFloorTiersWeightCouples => _oneFloorTiersWeightCouples;
    }
}
