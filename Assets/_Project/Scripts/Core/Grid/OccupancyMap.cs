using System;
using System.Collections.Generic;


namespace FutharksAdventure.Core
{
    /// <summary>
    /// Entity layer of a floor: which entity is on which tile.
    /// The only class allowed to change an entity's position; publishes EntityPlaced, EntityMoved and EntityRemoved.
    /// </summary>
    public class OccupancyMap
    {
        // --- Private Fields ---
        private EventBus _eventBus;
        private readonly Dictionary<GridPosition, Entity> _occupancyDico = new Dictionary<GridPosition, Entity>();

        // --- Ctor ---

        public OccupancyMap(EventBus eventBus)
        {
            Guard.NotNull(eventBus, nameof(eventBus));

            _eventBus = eventBus;
        }

        // --- Public Methods ---
        // -- Modification --
        public void Place(Entity entity, GridPosition position)
        {
            Guard.NotNull(entity, nameof(entity));
            if (IsOccupied(position))
                throw new InvalidOperationException("The target tile is already occupied");
            if (IsPlaced(entity))
                throw new InvalidOperationException("The entity is already placed");

            _occupancyDico[position] = entity;
            entity.Position = position;
            entity.LastPosition = position;

            _eventBus.Publish(new EntityPlaced(entity, position));
        }

        /// <exception cref="InvalidOperationException">The tile is occupied or the entity is not placed.</exception>
        public void Move(Entity entity, GridPosition position)
        {
            Guard.NotNull(entity, nameof(entity));
            if (IsOccupied(position))
                throw new InvalidOperationException("The target tile is already occupied");
            if (!IsPlaced(entity))
                throw new InvalidOperationException("The entity must be placed before being moved");

            _occupancyDico.Remove(entity.Position);
            _occupancyDico[position] = entity;

            entity.LastPosition = entity.Position;
            entity.Position = position;

            _eventBus.Publish(new EntityMoved(entity, entity.LastPosition, position));
        }

        /// <exception cref="InvalidOperationException">The entity is not on its recorded tile.</exception>
        public void Remove(Entity entity)
        {
            Guard.NotNull(entity, nameof(entity));
            if (_occupancyDico.TryGetValue(entity.Position, out var occupant) && occupant == entity)
            {
                _occupancyDico.Remove(entity.Position);
                _eventBus.Publish(new EntityRemoved(entity));
            }
            else if (IsOccupied(entity.Position))
                throw new InvalidOperationException("The given entity does not match the one recorded on this tile");
            else throw new InvalidOperationException("There is nothing to remove on this tile");
        }

        internal void Stay(Entity entity)
        {
            Guard.NotNull(entity, nameof(entity));
            if (GetEntity(entity.Position) != entity) throw new InvalidOperationException("The given entity does not match the one recorded on this tile");

            entity.LastPosition = entity.Position;
        }

        // -- Queries --
        public bool IsOccupied(GridPosition position)
        {
            return _occupancyDico.ContainsKey(position);
        }

        /// <summary>
        /// Returns null if the tile is free.
        /// </summary>
        public Entity GetEntity(GridPosition position)
        {
            return _occupancyDico.GetValueOrDefault(position, null);
        }

        // --- Private Methods ---
        private bool IsPlaced(Entity entity)
        {
            Guard.NotNull(entity, nameof(entity));

            return _occupancyDico.TryGetValue(entity.Position, out var occupant)
                && occupant == entity;
        }
    }
}
