using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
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

            if (capVector == Direction.None.ToGridOffset())
            {
                result.Add((Direction.None, 0));

                foreach (Direction dir in DirectionExtensions.AllCardinals)
                {
                    if (validDirections.Contains(dir))
                        result.Add((dir, 1));
                }
            }
            else
            {                
                result.Add((Direction.None, _enemyBrainSettings.StrollStayProbability));

                foreach (Direction dir in DirectionExtensions.AllCardinals)
                {
                    if (!validDirections.Contains(dir))
                        continue;

                    if (dir.ToGridOffset() == capVector)
                        result.Add((dir, _enemyBrainSettings.StrollForwardProbability));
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
