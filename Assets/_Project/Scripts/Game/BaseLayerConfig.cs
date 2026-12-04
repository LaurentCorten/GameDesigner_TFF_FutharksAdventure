using UnityEngine;

namespace FutharksAdventure.Game
{
    [CreateAssetMenu(fileName = "BaseLayerConfig", menuName = "FutharksAdventure/BaseLayerConfig")]
    public class BaseLayerConfig : ScriptableObject
    {
        [SerializeField, Min(1)] int _minRoomSize = 3;
        [SerializeField, Min(1)] int _maxRoomSize = 7;
        [SerializeField, Min(2)] int _nbRoomsInLength = 3;
        [SerializeField, Min(1)] int _distanceMinEntryExit = 3;
        [SerializeField, Range(0, 100)] int _chancesOf1x1 = 5;

        public int MinRoomSize => _minRoomSize;
        public int MaxRoomSize => _maxRoomSize;
        public int NbRoomsInLength => _nbRoomsInLength;
        public int DistanceMinEntryExit => _distanceMinEntryExit;
        public int ChancesOf1x1 => _chancesOf1x1;

    }
}
