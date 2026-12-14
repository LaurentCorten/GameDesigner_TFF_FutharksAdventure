using System.Collections.Generic;


namespace FutharksAdventure.Core
{
    /// <summary>
    /// A way of moving: gives a weight to each valid direction, then the <see cref="EnemyBrain"/> draws one.
    /// </summary>
    internal interface IBrainBehaviour
    {
        List<(Direction direction, int weight)> EstablishWeightList(List<Direction> validDirections);
    }
}
