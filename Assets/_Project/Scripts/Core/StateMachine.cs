using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    public class StateMachine<TState, TTrigger> where TTrigger : struct, Enum where TState : class, IState
    {
        private readonly Dictionary<(TState, TTrigger), TState> _transitions = new();
        public TState Current { get; }

        public void Start(TState initial) {  }

        public void Fire(TTrigger trigger) {  }


        public Step1 In(TState sourceState)
        { return new Step1(sourceState, this); }

        public class Step1
        {
            private readonly TState _sourceState;
            private readonly StateMachine<TState, TTrigger> _stateMachine;

            internal Step1(TState sourceState, StateMachine<TState, TTrigger> stateMachine)
            {
                _sourceState = sourceState;
                _stateMachine = stateMachine;
            }

            public Step2 On(TTrigger trigger)
            { return new Step2(trigger, _sourceState, _stateMachine); }
        }

        public class Step2
        {
            private readonly TTrigger _trigger;
            private readonly TState _sourceState;
            private readonly StateMachine<TState, TTrigger> _stateMachine;

            internal Step2(TTrigger trigger, TState sourceState, StateMachine<TState, TTrigger> stateMachine)
            {
                _trigger = trigger;
                _sourceState = sourceState;
                _stateMachine = stateMachine;
            }

            public Step3 Goto(TState nextState)
            {
                _stateMachine._transitions.Add((_sourceState, _trigger), nextState);
                return new Step3((_sourceState, _trigger), _stateMachine); 
            }
        }

        public class Step3
        {
            private readonly (TState _sourceState, TTrigger _trigger) _key;
            private readonly StateMachine<TState, TTrigger> _stateMachine;

            internal Step3((TState sourceState, TTrigger trigger) key, StateMachine<TState, TTrigger> stateMachine)
            {
                _key = key;
                _stateMachine = stateMachine;
            }

            public void Execute(Action action)
            { }
        }
    }
}
