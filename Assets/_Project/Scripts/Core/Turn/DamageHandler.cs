using System;


namespace FutharksAdventure.Core
{
    public class DamageHandler
    {
        private readonly EventBus _eventBus;
        private readonly OccupancyMap _occupancyMap;

        public DamageHandler(EventBus eventBus, OccupancyMap occupancyMap)
        {
            _eventBus = Guard.NotNull(eventBus, nameof(eventBus));
            _occupancyMap = Guard.NotNull(occupancyMap, nameof(occupancyMap));
        }

        public void ApplyDamage(Creature target, int amount)
        {
            Guard.NotNull(target, nameof(target));
            if (target.IsDead) throw new InvalidOperationException();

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
