using FutharksAdventure.Core;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace FutharksAdventure.Game
{
    public class PlayerHurtFlash : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float _maxAlpha;
        [SerializeField, Min(0.01f)] private float _flashDuration;
        [SerializeField] private Color _damageColor;
        [SerializeField] private Color _healColor;
        [SerializeField] private Image _image;

        private float _flashChrono = 0f;
        private Color _currentColor;
        private EventBus _eventBus;


        // --- Ctor ---
        public void Init(EventBus eventBus)
        {
            GameGuard.NotNull(eventBus, nameof(eventBus));

            _eventBus?.Unsubscribe<HealthChanged>(OnHealthChanged);
            _eventBus = eventBus;
            _eventBus.Subscribe<HealthChanged>(OnHealthChanged);

            ResetFlash();
        }


        // --- Life Cycle ---
        private void Update()
        {
            // Only runs during a flash: the component is disabled otherwise
            _flashChrono += Time.deltaTime;

            if (_flashChrono >= _flashDuration)
            {
                ResetFlash();
                return;
            }

            float flashFactor = Mathf.PingPong(_flashChrono / _flashDuration * 2f, 1f);
            SetAlpha(Mathf.Lerp(0f, _maxAlpha, flashFactor));
        }

        private void OnDestroy()
        {
            _eventBus?.Unsubscribe<HealthChanged>(OnHealthChanged);
        }


        // --- Private Methods ---
        private void ResetFlash()
        {
            _flashChrono = 0f;
            SetAlpha(0f);
            enabled = false;
        }

        private void SetAlpha(float alpha)
        {
            _currentColor.a = alpha;
            _image.color = _currentColor;
        }

        // -- CallBacks --
        private void OnHealthChanged(HealthChanged evt)
        {
            if (evt.Creature is not Player) return;

            _currentColor = evt.Amount < 0 ? _damageColor : _healColor;
            _flashChrono = 0f;
            SetAlpha(0f);
            enabled = true;
        }
    }
}
