using System;



namespace FutharksAdventure.Core
{
    public class StayAction : GameAction
    {
        private readonly Entity _entity;
        private readonly OccupancyMap _occupancy;

        public StayAction(Entity entity, OccupancyMap occupancy)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));
            if (occupancy is null) throw new ArgumentNullException(nameof(occupancy));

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
