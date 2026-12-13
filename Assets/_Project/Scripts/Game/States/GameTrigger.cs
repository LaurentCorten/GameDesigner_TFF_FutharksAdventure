namespace FutharksAdventure.Game
{
    /// <summary>
    /// Triggers of the game state machine (Menu, Run, Death).
    /// </summary>
    public enum GameTrigger
    {
        NewRun,
        PlayerDied,
        BackToMenu
    }
}
