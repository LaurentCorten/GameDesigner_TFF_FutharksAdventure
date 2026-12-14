using System;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Layout settings of a floor (rooms, 1x1 crossings, entry and exit). Checked in the editor against the BaseLayerDto rules.
    /// </summary>
    [CreateAssetMenu(fileName = "BaseLayerConfig", menuName = "FutharksAdventure/BaseLayerConfig")]
    public class BaseLayerConfig : ScriptableObject
    {
        [SerializeField, Min(1)] int _minRoomSize = 3;
        [SerializeField, Min(1)] int _maxRoomSize = 7;
        [SerializeField, Min(2)] int _nbRoomsInLength = 3;
        [SerializeField, Min(1)] int _distanceMinEntryExit = 3;
        [SerializeField, Range(0, 10)] int _chancesOf1x1 = 5;
        [SerializeField, Min(0)] int _maxNb1x1 = 2;
        [SerializeField, Min(1)] int _maxGenerationAttempts = 10;

        public int MinRoomSize => _minRoomSize;
        public int MaxRoomSize => _maxRoomSize;
        public int NbRoomsInLength => _nbRoomsInLength;
        public int DistanceMinEntryExit => _distanceMinEntryExit;
        public int ChancesOf1x1 => _chancesOf1x1;
        public int MaxNb1x1 => _maxNb1x1;
        public int MaxGenerationAttempts => _maxGenerationAttempts;

        private void OnValidate() => ConfigValidator.TryMap(this, () => this.ToBaseLayerDto());
    }
}
