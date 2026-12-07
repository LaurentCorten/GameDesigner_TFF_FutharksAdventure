using FutharksAdventure.Core;
using UnityEngine;


namespace FutharksAdventure.Game
{
    public class EntityView : MonoBehaviour
    {

        //--- Public Methods ---
        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }
    }
}
