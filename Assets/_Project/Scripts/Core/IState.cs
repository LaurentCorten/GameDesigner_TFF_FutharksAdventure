namespace FutharksAdventure.Core
{
    /// <summary>
    /// A state of the <see cref="StateMachine{TState, TTrigger}"/>. OnEnter and OnExit hold what is true whatever the transition;
    /// anything that depends on the path goes into the transition action.
    /// </summary>
    public interface IState
    {
        void OnEnter();
        void OnExit();
    }
}
