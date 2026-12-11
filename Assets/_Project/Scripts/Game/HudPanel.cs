using UnityEngine;

namespace FutharksAdventure.Game
{
    public class HudPanel : MonoBehaviour
    {
        public void Show() => gameObject.SetActive(true);

        public void Hide() => gameObject.SetActive(false);
    }
}
