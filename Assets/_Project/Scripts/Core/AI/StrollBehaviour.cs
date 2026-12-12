using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Stroll: weights each direction relative to the enemy's heading (forward, sides, backward, stay).
    /// </summary>
    internal class StrollBehaviour : IBrainBehaviour
    {
        private readonly EnemyBrainSettings _enemyBrainSettings;
        private readonly Enemy _self;

        public StrollBehaviour(EnemyBrainSettings enemyBrainSettings, Enemy self)
        {
            _enemyBrainSettings = enemyBrainSettings;
            _self = self;
        }

        public List<(Direction direction, int weight)> EstablishWeightList(List<Direction> validDirections)
        {
            List<(Direction direction, int weight)> result = new();
            GridPosition capVector = _self.Position - _self.LastPosition;

            // No heading (just placed or stayed): valid directions all equal, never stay twice in a row
            if (capVector == Direction.None.ToGridOffset())
            {
                result.Add((Direction.None, 0));

                foreach (Direction dir in DirectionExtensions.AllCardinals)
                {
                    if (validDirections.Contains(dir))
                        result.Add((dir, 1));
                }
            }

            // Heading: weights from the settings
            else
            {
                result.Add((Direction.None, _enemyBrainSettings.StrollStayProbability));

                foreach (Direction dir in DirectionExtensions.AllCardinals)
                {
                    if (!validDirections.Contains(dir))
                        continue;

                    if (dir.ToGridOffset() == capVector)
                        result.Add((dir, _enemyBrainSettings.StrollForwardProbability));

                    // Same axis as the heading but not forward: backward
                    else if (new GridPosition(Math.Abs(capVector.X), Math.Abs(capVector.Y)) - new GridPosition(Math.Abs(dir.ToGridOffset().X), Math.Abs(dir.ToGridOffset().Y)) == Direction.None.ToGridOffset())
                        result.Add((dir, _enemyBrainSettings.StrollBackwardProbability));
                    else
                        result.Add((dir, _enemyBrainSettings.StrollEachSideProbability));
                }
            }

            return result;
        }
    }
}
