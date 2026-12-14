namespace FutharksAdventure.Core
{
    /// <summary>
    /// Result of a finished run: written when the player dies, read by the death screen.
    /// </summary>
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
