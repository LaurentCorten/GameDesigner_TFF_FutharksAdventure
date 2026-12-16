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

        private float _flashChrono = 0f;
        private bool _isFlashing = false;
        private Color _currentColor;
        private EventBus _eventBus;
        private Image _image;


        // --- Ctor ---
        public void Init(EventBus eventBus)
        {
            GameGuard.NotNull(eventBus, nameof(eventBus));

            _eventBus?.Unsubscribe<HealthChanged>(OnHealthChanged);
            _eventBus = eventBus;
            _eventBus.Subscribe<HealthChanged>(OnHealthChanged);

            _flashChrono = 0;
            _isFlashing = false;
            enabled = false;
        }



        // --- Life Cycle ---
        private void Awake()
        {
            _image = GetComponent<Image>();
            enabled = false;
            _currentColor = _image.color;
        }

        private void Update()
        {
            if (_isFlashing)
            {
                _flashChrono += Time.deltaTime;
                if (_flashChrono >= _flashDuration) _isFlashing = false;
            }
            else enabled = false;

            float flashFactor = _isFlashing ? Mathf.PingPong(_flashChrono / _flashDuration * 2f, 1f) : 0f;
            float alpha = _isFlashing ? Mathf.Lerp(0, _maxAlpha, flashFactor) : 0;

            _currentColor.a = alpha;

            _image.color = _currentColor;

        }

        private void OnDestroy()
        {
            _eventBus?.Unsubscribe<HealthChanged>(OnHealthChanged);
        }

        // --- Private Methods ---
        // -- CallBacks --
        private void OnHealthChanged(HealthChanged evt)
        {
            if(evt.Creature is Player)
            {
                _currentColor = evt.Amount < 0 ? _damageColor : _healColor;
                _currentColor.a = 0;
                _image.color = _currentColor;
                _flashChrono = 0;
                _isFlashing = true;
                enabled = true;
            }
        }
    }
}
