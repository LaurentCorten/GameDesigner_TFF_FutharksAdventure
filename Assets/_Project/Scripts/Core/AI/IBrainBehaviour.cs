using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    internal interface IBrainBehaviour
    {
        List<(Direction direction, int weight)> EstablishWeightList(List<Direction> validDirections);
    }
}
