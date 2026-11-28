using System;



namespace FutharksAdventure.Core
{
    public class StrollChaseBrain : IEnemyBrain
    {
        private Enemy _guardEnemy;
        private Player _player;
        private object _value;
        private OccupancyMap _occupancy;
        private IntentResolver _resolver;
        private Random _fakeRandom;
        private EnemyBrainSettings _guardSettings;

        public Enemy Self => _guardEnemy;

        public StrollChaseBrain(Enemy guardEnemy, Player player, object value, OccupancyMap occupancy, IntentResolver resolver, Random fakeRandom, EnemyBrainSettings guardSettings)
        {
            _guardEnemy = guardEnemy;
            _player = player;
            _value = value;
            _occupancy = occupancy;
            _resolver = resolver;
            _fakeRandom = fakeRandom;
            _guardSettings = guardSettings;
        }

        public GameAction Decide()
        {
            throw new NotImplementedException();
        }
    }
}
