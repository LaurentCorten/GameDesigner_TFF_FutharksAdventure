using System;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Main menu: its buttons raise requests, the game state decides what to do with them.
    /// </summary>
    public class MenuPanel : MonoBehaviour
    {
        public event Action NewRunRequested;
        public event Action QuitRequested;


        public void Show() => gameObject.SetActive(true);

        public void Hide() => gameObject.SetActive(false);

        public void OnNewRunPressed() => NewRunRequested?.Invoke();

        public void OnQuitPressed() => QuitRequested?.Invoke();

    }
}
