namespace FutharksAdventure.Core
{
    /// <summary>
    /// Staying in place: always accepted, publishes no event, and erases the entity's heading.
    /// </summary>
    public class StayAction : GameAction
    {
        private readonly Entity _entity;
        private readonly OccupancyMap _occupancy;

        public StayAction(Entity entity, OccupancyMap occupancy)
        {
            Guard.NotNull(entity, nameof(entity));
            Guard.NotNull(occupancy, nameof(occupancy));

            _entity = entity;
            _occupancy = occupancy;
        }

        public override bool CanExecute()
        {
            return true;
        }

        protected override void Execute()
        {
            _occupancy.Stay(_entity);
        }
    }
}
