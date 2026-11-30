using System;
using System.Collections.Generic;
using System.Linq;



namespace FutharksAdventure.Core
{
    internal class ChaseBehaviour : IBrainBehaviour
    {
        private readonly EnemyBrainSettings _enemyBrainSettings;
        private readonly Enemy _self;
        private readonly DistanceMap _distanceMap;


        public ChaseBehaviour(EnemyBrainSettings enemyBrainSettings, Enemy self, DistanceMap distanceMap)
        {
            _enemyBrainSettings = enemyBrainSettings;
            _self = self;
            _distanceMap = distanceMap;
        }

        public List<(Direction direction, int weight)> EstablishWeightList(List<Direction> validDirections)
        {
            List<(Direction direction, int weight)> result = new();

            IReadOnlyList<(Direction direction, int distance)> directionsValue = _distanceMap.GetDirectionsValues(_self.Position);

            List<Direction> closer = new();
            List<Direction> further = new();
            List<Direction> stay = new();
            int currentDistance = _distanceMap.GetTileValue(_self.Position);

            foreach ((Direction direction, int distance) kvp in directionsValue)
            {
                if (!validDirections.Contains(kvp.direction))
                    continue;

                int delta = kvp.distance - currentDistance;

                (delta switch
                {
                    -1 => closer,
                    0 => stay,
                    1 => further,
                    _ => throw new InvalidOperationException($"Écart de distance impossible : {delta}")
                }).Add(kvp.direction);
            }

            foreach(Direction dir in stay)
            {
                result.Add((dir, _enemyBrainSettings.ChaseStayProbability * (closer.Count == 0 ? 1 : closer.Count) * (further.Count == 0 ? 1 : further.Count)));
            }
            foreach(Direction dir in further)
            {
                result.Add((dir, _enemyBrainSettings.ChaseFurtherProbability * (closer.Count == 0 ? 1 : closer.Count) * (stay.Count == 0 ? 1 : stay.Count)));
            }
            foreach(Direction dir in closer)
            {
                result.Add((dir, _enemyBrainSettings.ChaseCloserProbability * (stay.Count == 0 ? 1 : stay.Count) * (further.Count == 0 ? 1 : further.Count)));
            }

            return result;
        }
    }
}
