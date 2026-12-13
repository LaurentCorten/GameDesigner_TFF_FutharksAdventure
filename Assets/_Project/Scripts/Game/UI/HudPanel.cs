using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Root of the in-run HUD, shown and hidden by the game states.
    /// </summary>
    public class HudPanel : MonoBehaviour
    {
        public void Show() => gameObject.SetActive(true);

        public void Hide() => gameObject.SetActive(false);
    }
}
