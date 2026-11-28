using System;



namespace FutharksAdventure.Core
{
    public class StayAction : GameAction
    {
        private Entity _entity;
        private OccupancyMap _occupancy;

        public StayAction(Entity entity, OccupancyMap occupancy)
        {
            if (entity is null) throw new ArgumentNullException();
            if (occupancy is null) throw new ArgumentNullException();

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
