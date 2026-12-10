using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    public class StateMachine<TState, TTrigger> where TTrigger : struct, Enum where TState : class, IState
    {
        // --- Private fields ---
        private TState _current = null;
        private bool _isTransitioning = false;
        private readonly Dictionary<(TState sourceState, TTrigger trigger), Arrival> _transitions = new();

        // --- Properties ---
        public TState Current => _current;


        // --- LifeCycle ---
        public void Start(TState initialState)
        {
            Guard.NotNull(initialState, nameof(initialState));
            if (_current is not null)
                throw new InvalidOperationException("La machine a déjà un état et ne peut être démarrée 2 fois");

            _current = initialState;

            _isTransitioning = true;
            initialState.OnEnter();
            _isTransitioning = false;
        }

        public void Fire(TTrigger trigger)
        {
            if (_current is null) throw new InvalidOperationException("On ne peut pas fire avant de Start !");
            if (_isTransitioning) throw new InvalidOperationException("Une autre transition est déjà en cours");
            if (!_transitions.TryGetValue((_current, trigger), out Arrival arrival))
                throw new InvalidOperationException("Il n'existe pas de transition depuis cet état pour ce trigger");

            _isTransitioning = true;
            _current.OnExit();
            arrival.ArrivalAction?.Invoke();
            _current = arrival.ArrivalState;
            _current.OnEnter();
            _isTransitioning = false;
        }


        // --- Public Methods ---
        public OnRoot In(TState sourceState)
        {
            Guard.NotNull(sourceState, nameof(sourceState));
            return new OnRoot(sourceState, this); 
        }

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

        internal class Arrival
        {
            private readonly TState _arrivalState;

            public TState ArrivalState => _arrivalState;
            public Action ArrivalAction { get; private set; }

            public Arrival (TState arrivalState)
            {
                Guard.NotNull(arrivalState, nameof(arrivalState));
                _arrivalState = arrivalState;
                ArrivalAction = null;
            }

            public void SetAction(Action action)
            {
                Guard.NotNull(action, nameof(action));
                if (ArrivalAction is not null)
                    throw new InvalidOperationException("Une action a déjà été assignée à cette transition !");

                ArrivalAction = action;
            }
        }
    }
}
