using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Generic state machine driven by a transition table, configured with a fluent syntax:
    /// <c>In(stateA).On(trigger).Goto(stateB).Execute(action);</c> (Execute is optional).
    /// A transition runs: OnExit of the current state, then the transition action, then OnEnter of the next state.
    /// </summary>
    public class StateMachine<TState, TTrigger> where TTrigger : struct, Enum where TState : class, IState
    {
        // --- Private Fields ---
        private bool _isTransitioning = false;
        private TState _current = null;
        private readonly Dictionary<(TState sourceState, TTrigger trigger), Arrival> _transitions = new();

        // --- Properties ---
        public TState Current => _current;


        // --- Life Cycle ---
        /// <summary>
        /// Enters the initial state. Can only be called once.
        /// </summary>
        public void Start(TState initialState)
        {
            Guard.NotNull(initialState, nameof(initialState));
            if (_current is not null)
                throw new InvalidOperationException("The machine already has a state and cannot be started twice");

            _current = initialState;

            _isTransitioning = true;
            initialState.OnEnter();
            _isTransitioning = false;
        }

        /// <summary>
        /// Runs the transition registered for the current state and this trigger.
        /// </summary>
        /// <exception cref="InvalidOperationException">Called before Start, during another transition (from OnExit, an action or OnEnter), or with no matching transition.</exception>
        public void Fire(TTrigger trigger)
        {
            if (_current is null) throw new InvalidOperationException("Cannot fire before Start!");
            if (_isTransitioning) throw new InvalidOperationException("Another transition is already in progress");
            if (!_transitions.TryGetValue((_current, trigger), out Arrival arrival))
                throw new InvalidOperationException("There is no transition from this state for this trigger");

            _isTransitioning = true;
            _current.OnExit();
            arrival.ArrivalAction?.Invoke();
            _current = arrival.ArrivalState;
            _current.OnEnter();
            _isTransitioning = false;
        }


        // --- Public Methods ---
        /// <summary>
        /// First step of a transition declaration: the source state.
        /// </summary>
        public OnRoot In(TState sourceState)
        {
            Guard.NotNull(sourceState, nameof(sourceState));
            return new OnRoot(sourceState, this);
        }

        // --- Fluent Steps ---
        /// <summary>Second step: the trigger.</summary>
        public class OnRoot
        {
            private readonly TState _sourceState;
            private readonly StateMachine<TState, TTrigger> _stateMachine;

            internal OnRoot(TState sourceState, StateMachine<TState, TTrigger> stateMachine)
            {
                Guard.NotNull(sourceState, nameof(sourceState));
                Guard.NotNull(stateMachine, nameof(stateMachine));

                _sourceState = sourceState;
                _stateMachine = stateMachine;
            }

            public GotoRoot On(TTrigger trigger)
            {
                return new GotoRoot(trigger, _sourceState, _stateMachine);
            }
        }

        /// <summary>Third step: the target state. Registers the transition (a duplicate throws).</summary>
        public class GotoRoot
        {
            private readonly TTrigger _trigger;
            private readonly TState _sourceState;
            private readonly StateMachine<TState, TTrigger> _stateMachine;

            internal GotoRoot(TTrigger trigger, TState sourceState, StateMachine<TState, TTrigger> stateMachine)
            {
                Guard.NotNull(sourceState, nameof(sourceState));
                Guard.NotNull(stateMachine, nameof(stateMachine));

                _trigger = trigger;
                _sourceState = sourceState;
                _stateMachine = stateMachine;
            }

            public ExecuteRoot Goto(TState nextState)
            {
                Guard.NotNull(nextState, nameof(nextState));

                Arrival arrival = new Arrival(nextState);
                _stateMachine._transitions.Add((_sourceState, _trigger), arrival);
                return new ExecuteRoot(arrival);
            }
        }

        /// <summary>Optional last step: the action run during the transition (one at most).</summary>
        public class ExecuteRoot
        {
            private readonly Arrival _arrival;

            internal ExecuteRoot(Arrival arrival)
            {
                Guard.NotNull(arrival, nameof(arrival));
                _arrival = arrival;
            }

            public void Execute(Action action)
            {
                Guard.NotNull(action, nameof(action));
                _arrival.SetAction(action);
            }
        }

        /// <summary>Target state of a transition and its optional action.</summary>
        internal class Arrival
        {
            private readonly TState _arrivalState;

            public TState ArrivalState => _arrivalState;
            public Action ArrivalAction { get; private set; }

            public Arrival(TState arrivalState)
            {
                Guard.NotNull(arrivalState, nameof(arrivalState));
                _arrivalState = arrivalState;
                ArrivalAction = null;
            }

            public void SetAction(Action action)
            {
                Guard.NotNull(action, nameof(action));
                if (ArrivalAction is not null)
                    throw new InvalidOperationException("An action has already been assigned to this transition!");

                ArrivalAction = action;
            }
        }
    }
}
