namespace FutharksAdventure.Core
{
    /// <summary>
    /// Shared envelope that lives as long as the app: the run writes its result into it when the player dies, and the death screen reads it.
    /// </summary>
    public class RunResultHolder
    {
        public RunResultDto RunResult { get; set; }
    }
}
