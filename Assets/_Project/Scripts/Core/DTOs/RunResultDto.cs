using System;

namespace FutharksAdventure.Core
{
    public readonly struct RunResultDto
    {
        public int Score { get; }
        public int FloorReached { get; }
        public int Seed { get; }

        public RunResultDto(int score, int floorReached, int seed)
        {
            Score = score;
            FloorReached = floorReached;
            Seed = seed;
        }
    }
}
