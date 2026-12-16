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
        private string _textContent;
        private Color _textColor;
        private Vector3 _startPosition;
        private TextMeshPro _TMPObject;


        // --- Ctor ---
        public void Init(Vector3 startPosition, Color textColor, string textContent)
        {
            _startPosition = startPosition;
            _textColor = textColor;
            _textContent = textContent;

            _TMPObject.text = _textContent;
            _TMPObject.color = _textColor;
        }


        // --- Life Cycle ---
        private void Awake()
        {
            _TMPObject = GetComponentInChildren<TextMeshPro>();
        }

        void Update()
        {
            _elapsedTime += Time.deltaTime;
            float percentageComplete = _elapsedTime / _floatingDuration;
            float lerpFactor = 1 - (1 - percentageComplete) * (1 - percentageComplete);

            transform.position = Vector3.Lerp(_startPosition, _startPosition + Vector3.up, lerpFactor);

            if (percentageComplete >= 1) Destroy(gameObject);
        }
    }
}
