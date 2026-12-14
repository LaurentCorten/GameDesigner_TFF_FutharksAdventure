using UnityEngine;


namespace FutharksAdventure.Game
{
    /// <summary>
    /// Visual of an entity. Passive: it is created, moved and destroyed by the <see cref="OccupancyView"/>.
    /// </summary>
    public class EntityView : MonoBehaviour
    {
        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }
    }
}
