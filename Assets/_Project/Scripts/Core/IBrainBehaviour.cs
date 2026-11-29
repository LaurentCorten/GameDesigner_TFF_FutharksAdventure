using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    internal interface IBrainBehaviour
    {
        IReadOnlyList<(Direction direction, int weight)> EstablishWeightList();
    }
}
