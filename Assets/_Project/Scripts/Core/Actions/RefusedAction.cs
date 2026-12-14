
namespace FutharksAdventure.Core
{
    /// <summary>
    /// Null Object: an action that is always refused, returned instead of null when no action applies.
    /// </summary>
    public class RefusedAction : GameAction
    {
        public override bool CanExecute()
        {
            return false;
        }

        protected override void Execute()
        {
            // NOOP
        }
    }
}
