using System;
using UnityEngine;

namespace FutharksAdventure.Game
{
    public class MenuPanel : MonoBehaviour
    {
        public event Action NewRunRequired;
        public event Action QuitRequired;


        public void Show() => gameObject.SetActive(true);

        public void Hide() => gameObject.SetActive(false);

        public void OnNewRunPressed() => NewRunRequired?.Invoke();

        public void OnQuitPressed() => QuitRequired?.Invoke();

    }
}
