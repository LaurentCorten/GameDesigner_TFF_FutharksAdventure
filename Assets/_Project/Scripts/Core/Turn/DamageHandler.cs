using System;


namespace FutharksAdventure.Core
{
    /// <summary>
    /// Single entry point for damage: applies it, publishes HealthChanged and handles death
    /// (PlayerDied, or EnemyDied and removal from the map).
    /// </summary>
    public class DamageHandler
    {
        private readonly EventBus _eventBus;
        private readonly OccupancyMap _occupancyMap;

        public DamageHandler(EventBus eventBus, OccupancyMap occupancyMap)
        {
            _eventBus = Guard.NotNull(eventBus, nameof(eventBus));
            _occupancyMap = Guard.NotNull(occupancyMap, nameof(occupancyMap));
        }

        /// <exception cref="InvalidOperationException">The target is already dead: reveals a bug.</exception>
        public void ApplyDamage(Creature target, int amount)
        {
            Guard.NotNull(target, nameof(target));
            if (target.IsDead) throw new InvalidOperationException("Target is already dead!");

            target.TakeDamage(amount);
            _eventBus.Publish(new HealthChanged(target, -amount));

            if (target.IsDead)
            {

                if (target is Player)
                    _eventBus.Publish(new PlayerDied());
                else if (target is Enemy enemy)
                {
                    _occupancyMap.Remove(target);
                    _eventBus.Publish(new EnemyDied(enemy));
                }
            }
        }
    }
}
