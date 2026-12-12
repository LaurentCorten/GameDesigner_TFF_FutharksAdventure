


namespace FutharksAdventure.Core
{
    /// <summary>
    /// Base of every action, used by the player and the enemies alike.
    /// A refused action returns false (no exception); an exception always reveals a bug.
    /// </summary>
    public abstract class GameAction
    {
        /// <summary>
        /// Runs the action only if <see cref="CanExecute"/> accepts it.
        /// </summary>
        public bool TryExecute()
        {
            if (!CanExecute())
                return false;

            Execute();
            return true;
        }

        public abstract bool CanExecute();

        protected abstract void Execute();
    }
}
