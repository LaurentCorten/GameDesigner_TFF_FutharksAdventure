using FutharksAdventure.Core;
using TMPro;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Shows "Floor N" when a floor starts: fade in, hold, fade out. Never blocks the input.
    /// </summary>
    public class FloorBanner : MonoBehaviour
    {
        // --- Private Fields ---
        [SerializeField, Min(0.01f)] private float _fadeInDuration = 0.3f;
        [SerializeField, Min(0.01f)] private float _holdDuration = 1f;
        [SerializeField, Min(0.01f)] private float _fadeOutDuration = 0.5f;
        [SerializeField] private TextMeshProUGUI _text;

        private float _chrono = 0f;
        private EventBus _eventBus;

        private float TotalDuration => _fadeInDuration + _holdDuration + _fadeOutDuration;




        // --- Ctor ---
        public void Init(EventBus eventBus)
        {
            GameGuard.NotNull(eventBus, nameof(eventBus));
            GameGuard.NotNull(_text, nameof(_text));

            _eventBus?.Unsubscribe<FloorStarted>(OnFloorStarted);
            _eventBus = eventBus;
            _eventBus.Subscribe<FloorStarted>(OnFloorStarted);

            // A banner interrupted by the end of the previous run must not resume
            _chrono = 0f;
            _text.alpha = 0f;
            enabled = false;
        }


        // --- Life Cycle ---
        private void Update()
        {
            _chrono += Time.deltaTime;

            // Rises during the fade in, decreases during the fade out, clamped to 1 in between
            float alpha = Mathf.Clamp01(Mathf.Min(_chrono / _fadeInDuration, (TotalDuration - _chrono) / _fadeOutDuration));
            _text.alpha = alpha;

            if (_chrono >= TotalDuration)
                enabled = false;
        }

        private void OnDestroy()
        {
            _eventBus?.Unsubscribe<FloorStarted>(OnFloorStarted);
        }


        // --- Private Methods ---
        // -- CallBacks --
        private void OnFloorStarted(FloorStarted evt)
        {
            _text.text = $"> Floor {evt.FloorNumber} <";
            _chrono = 0f;
            _text.alpha = 0f;
            enabled = true;
        }
    }
}