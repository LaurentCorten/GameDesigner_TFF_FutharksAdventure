using System;
using UnityEngine;


namespace FutharksAdventure.Game
{
    /// <summary>
    /// Visual of an entity. Passive: it is created, moved and destroyed by the <see cref="OccupancyView"/>.
    /// </summary>
    public class EntityView : MonoBehaviour
    {

        private SpriteRenderer _spriteRenderer;
        private bool _shouldBlink = false;
        private float _blinkChrono = 0f;
        private float _blinkDuration;
        private Color _startColor;
        private Color _blinkColor;
        private bool _shouldFadeAway = false;
        private float _fadeChrono = 0f;
        private float _fadeDuration = 0.3f;

        private void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void Update()
        {
            if (_shouldBlink) Blink();
            if (_shouldFadeAway) FadeAway();
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void StartBlink (Color blinkColor, float blinkDuration = 0.3f)
        {
            _startColor = _spriteRenderer.color;
            _blinkColor = blinkColor;
            _blinkDuration = blinkDuration;
            _blinkChrono = 0;
            _shouldBlink = true;
        }

        public void StartFadeAway() => _shouldFadeAway = true;


        private void Blink()
        {
            _blinkChrono += Time.deltaTime;
            float lerpratio = _blinkChrono / _blinkDuration;

            if (lerpratio < 1)
                _spriteRenderer.color = Color.Lerp(_startColor, _blinkColor, lerpratio);
            else if (lerpratio < 2)
                _spriteRenderer.color = Color.Lerp(_blinkColor, _startColor, lerpratio);
            else
                _shouldBlink = false;
        }

        private void FadeAway()
        {
            _fadeChrono += Time.deltaTime;
            float lerpratio = _fadeChrono / _fadeDuration;
            Color color = _spriteRenderer.color;

            
            color.a = Mathf.Lerp(1f, 0f, lerpratio);
            _spriteRenderer.color = color;

            if (lerpratio >= 1)
                Destroy(gameObject);
        }
    }
}
