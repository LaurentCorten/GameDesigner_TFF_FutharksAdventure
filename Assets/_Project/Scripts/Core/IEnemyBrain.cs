using System;



namespace FutharksAdventure.Core
{
    public interface IEnemyBrain
    {
        public Enemy Self { get; }

        public GameAction Decide();
    }
}
