using System;

namespace FutharksAdventure.Core
{
    public interface IState
    {
        void OnEnter();
        void OnExit();
    }
}
