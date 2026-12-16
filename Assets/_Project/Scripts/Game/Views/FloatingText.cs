using TMPro;
using UnityEngine;

namespace FutharksAdventure.Game
{
    public class FloatingText : MonoBehaviour
    {
        // --- Private Fields ---
        // -- Serialized --
        [SerializeField] private float _floatingDuration = 1.0f;

        // -- Received --
        private Vector3 _startPosition;
        private Color _textColor;
        private string _textContent;


        // -- Generated --
        private float _elapsedTime = 0;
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

            transform.position = Vector3.Lerp(_startPosition, _startPosition + Vector3.up, percentageComplete);

            if (percentageComplete >= 1) Destroy(gameObject);
        }
    }
}
