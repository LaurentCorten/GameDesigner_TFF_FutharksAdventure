using System;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Derives each floor's seed from the run seed, so that a run is reproducible without consecutive floors getting consecutive seeds.
    /// </summary>
    public static class FloorSeed
    {
        private const uint SPLIT_CONSTANTE = 0x9E3779B9U;
        public static int Derive(int runSeed, int floorNumber)
        {
            if (floorNumber <= 0) throw new ArgumentOutOfRangeException(nameof(floorNumber),"Floor number can't be lesser than 1");

            return (int)Mix((uint)runSeed + (uint)floorNumber * SPLIT_CONSTANTE);
        }

        private static uint Mix(uint x)
        {
            x ^= x >> 16;
            x *= 0x7feb352dU;
            x ^= x >> 15;
            x *= 0x846ca68bU;
            x ^= x >> 16;
            return x;
        }
    }
}
