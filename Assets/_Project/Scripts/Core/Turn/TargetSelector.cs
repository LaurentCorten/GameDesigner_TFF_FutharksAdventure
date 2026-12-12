using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Picks the hatchet target: the closest creature in a clear line on the 4 cardinal directions,
    /// within the thrower's VisionRange and not adjacent. Ties: the last target, then the weakest.
    /// </summary>
    public class TargetSelector
    {
        private readonly FloorGrid _floorGrid;
        private readonly OccupancyMap _occupancyMap;
        private Creature _lastTarget;
        private readonly Dictionary<Creature, int> _accessibleTargets = new Dictionary<Creature, int>();

        public TargetSelector(FloorGrid floorGrid, OccupancyMap occupancyMap)
        {
            _floorGrid = Guard.NotNull(floorGrid, nameof(floorGrid));
            _occupancyMap = Guard.NotNull(occupancyMap, nameof(occupancyMap));
        }

        /// <summary>
        /// Returns null if no creature can be targeted.
        /// </summary>
        public Creature FindTarget(Creature thrower)
        {
            Guard.NotNull(thrower, nameof(thrower));

            Creature target = null;
            _accessibleTargets.Clear();

            // Check the 4 directions in order for candidates
            foreach (Direction direction in DirectionExtensions.AllCardinals)
                CheckDirection(direction, thrower);

            // No candidate: return null
            if (_accessibleTargets.Count == 0)
                return target;

            // Keep only the closest candidate(s)
            int distance = int.MaxValue;
            List<Creature> closestTargets = new List<Creature>();
            foreach (KeyValuePair<Creature, int> kvp in _accessibleTargets)
            {
                if (kvp.Value > distance)
                    continue;

                if (kvp.Value < distance)
                {
                    closestTargets.Clear();
                    distance = kvp.Value;
                }

                closestTargets.Add(kvp.Key);
            }

            // A single candidate: take it
            if (closestTargets.Count == 1)
                target = closestTargets[0];

            // Otherwise, the last target if it is among them
            else if (closestTargets.Contains(_lastTarget))
                target = _lastTarget;

            // Otherwise, the weakest one (the first of them in N/E/S/W order on a tie)
            else
            {
                int life = int.MaxValue;
                List<Creature> weakests = new List<Creature>();
                foreach (Creature creature in closestTargets)
                {
                    if (creature.CurrentHealth > life)
                        continue;

                    if (creature.CurrentHealth < life)
                    {
                        weakests.Clear();
                        life = creature.CurrentHealth;
                    }

                    weakests.Add(creature);
                }

                target = weakests[0];
            }

            return target;
        }

        public void RememberTarget(Creature target)
        {
            Guard.NotNull(target, nameof(target));

            _lastTarget = target;
        }

        private void CheckDirection(Direction direction, Creature thrower)
        {
            GridPosition checkedPosition = thrower.Position;
            bool keepGoing = true;

            while (keepGoing)
            {
                checkedPosition += direction.ToGridOffset();
                int distance = CheckDistance(checkedPosition, thrower.Position);
                if (distance > thrower.VisionRange)
                    return;
                keepGoing = KeepGoing(checkedPosition, thrower, distance);
            }
        }

        /// <summary>
        /// Checks whether the line of sight continues past this tile, and records a creature found on it as a candidate.
        /// </summary>
        private bool KeepGoing(GridPosition checkedPosition, Creature thrower, int distance)
        {
            // A non-walkable tile blocks the line of sight
            if (!_floorGrid.IsWalkable(checkedPosition))
                return false;

            Entity occupant = _occupancyMap.GetEntity(checkedPosition);

            // Nothing on the tile: the line of sight continues
            if (occupant is null)
                return true;

            // A creature on the tile blocks the line of sight
            if (occupant is Creature creature)
            {
                // Recorded as a candidate unless it is adjacent (melee range)
                if (distance > 1)
                    _accessibleTargets.Add(creature, distance);
                return false;
            }

            // TEMPORARY: until there are entities that are not creatures
            else return true;
        }

        private int CheckDistance(GridPosition targetPosition, GridPosition throwerPosition)
        {
            int distance = Math.Abs(targetPosition.X - throwerPosition.X) + Math.Abs(targetPosition.Y - throwerPosition.Y);

            return distance;
        }
    }
}
