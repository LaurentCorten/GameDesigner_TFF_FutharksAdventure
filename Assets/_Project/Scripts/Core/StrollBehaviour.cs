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

        public IReadOnlyList<(Direction direction, int weight)> EstablishWeightList()
        {
            List<(Direction direction, int weight)> wheights = new();
            GridPosition capVector = _self.Position - _self.LastPosition;

            if (capVector == Direction.None.ToGridOffset())
                wheights.Add((Direction.None, 0));
            else
                wheights.Add((Direction.None, _enemyBrainSettings.StrollStayProbability));

            foreach(Direction dir in DirectionExtensions.AllCardinals)
            {
                if (dir.ToGridOffset() == capVector)
                    wheights.Add((dir, _enemyBrainSettings.StrollForwardProbability));
                else if (new GridPosition(Math.Abs(capVector.X), Math.Abs(capVector.Y))- new GridPosition(Math.Abs(dir.ToGridOffset().X), Math.Abs(dir.ToGridOffset().Y)) == Direction.None.ToGridOffset())
                    wheights.Add((dir, _enemyBrainSettings.StrollBackwardProbability));
                else
                    wheights.Add((dir, _enemyBrainSettings.StrollLeftRightProbability));
            }

            return wheights;
        }
    }
}
