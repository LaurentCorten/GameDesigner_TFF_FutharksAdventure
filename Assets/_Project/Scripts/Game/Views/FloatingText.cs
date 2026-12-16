using TMPro;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Self-contained text that rises from a world position with an ease-out, then destroys itself.
    /// </summary>
    public class FloatingText : MonoBehaviour
    {
        // --- Private Fields ---
        [SerializeField] private float _floatingDuration = 1.0f;

        private float _elapsedTime = 0;
        private Vector3 _startPosition;
        private TextMeshPro _TMPObject;


        // --- Ctor ---
        public void Init(Vector3 startPosition, Color textColor, string textContent)
        {
            _startPosition = startPosition;

            _TMPObject.text = textContent;
            _TMPObject.color = textColor;
        }


        // --- Life Cycle ---
        private void Awake()
        {
            _TMPObject = GetComponentInChildren<TextMeshPro>();
            GameGuard.NotNull(_TMPObject, nameof(_TMPObject));
        }

        private void Update()
        {
            _elapsedTime += Time.deltaTime;
            float percentageComplete = Mathf.Clamp01(_elapsedTime / _floatingDuration);
            float lerpFactor = 1 - (1 - percentageComplete) * (1 - percentageComplete);

            transform.position = Vector3.Lerp(_startPosition, _startPosition + Vector3.up, lerpFactor);

            if (percentageComplete >= 1) Destroy(gameObject);
        }
    }
}
