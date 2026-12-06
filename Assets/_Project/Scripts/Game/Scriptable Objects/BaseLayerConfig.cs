using System;
using UnityEngine;

namespace FutharksAdventure.Game
{
    [CreateAssetMenu(fileName = "BaseLayerConfig", menuName = "FutharksAdventure/BaseLayerConfig")]
    public class BaseLayerConfig : ScriptableObject
    {
        [SerializeField, Min(1)]        int _minRoomSize = 3;
        [SerializeField, Min(1)]        int _maxRoomSize = 7;
        [SerializeField, Min(2)]        int _nbRoomsInLength = 3;
        [SerializeField, Min(1)]        int _distanceMinEntryExit = 3;
        [SerializeField, Range(0, 10)]  int _chancesOf1x1 = 5;
        [SerializeField, Min(0)]        int _maxNb1x1 = 2;
        [SerializeField, Min(1)]        int _maxGenerationAttempts = 10;

        public int MinRoomSize => _minRoomSize;
        public int MaxRoomSize => _maxRoomSize;
        public int NbRoomsInLength => _nbRoomsInLength;
        public int DistanceMinEntryExit => _distanceMinEntryExit;
        public int ChancesOf1x1 => _chancesOf1x1;
        public int MaxNb1x1 => _maxNb1x1;
        public int MaxGenerationAttempts => _maxGenerationAttempts;

        private void OnValidate()
        {
            if (_minRoomSize % 2 == 0)
                throw new ArgumentException("Nombre impair attendu", nameof(_minRoomSize));
            if (_maxRoomSize % 2 == 0)
                throw new ArgumentException("Nombre impair attendu", nameof(_maxRoomSize));
            if (_minRoomSize > _maxRoomSize)
                throw new ArgumentException("minRoomSize doit être plus petit ou égal à maxRoomSize");
            if (2 > (_nbRoomsInLength * _nbRoomsInLength) - _maxNb1x1)
                throw new ArgumentException($"Il doit toujours rester min 2 pièces si on retire {nameof(_maxNb1x1)} au nombre max de pièces !");
        }
    }
}
