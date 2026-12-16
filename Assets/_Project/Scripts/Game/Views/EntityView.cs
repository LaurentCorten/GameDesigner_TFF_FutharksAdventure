using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Visual of an entity. Passive: it is created, moved and destroyed by the <see cref="OccupancyView"/>, and plays the effects it is asked for.
    /// </summary>
    public class EntityView : MonoBehaviour
    {
        // --- Private Fields ---
        [SerializeField] private bool _spriteFacesLeft = false;
        
        private int _fadeSortingOrderOffset = 10;
        private float _blinkDuration = 0.2f;
        private float _fadeDuration = 0.2f;
        private float _blinkChrono = 0f;
        private float _fadeChrono = 0f;
        private bool _isBlinking = false;
        private bool _isFading = false;
        private Color _baseColor;
        private Color _blinkColor;
        private SpriteRenderer _spriteRenderer;


        // --- Life Cycle ---
        private void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            GameGuard.NotNull(_spriteRenderer, nameof(_spriteRenderer));

            _baseColor = _spriteRenderer.color;
            enabled = false;
        }

        private void Update()
        {
            AdvanceEffects();
            ApplyColor();

            if (_isFading && _fadeChrono >= _fadeDuration)
            {
                Destroy(gameObject);
                return;
            }

            if (!_isBlinking && !_isFading)
                enabled = false;
        }


        // --- Public Methods ---
        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        /// <summary>
        /// Turns the sprite toward the left or the right, whatever the side its art faces.
        /// </summary>
        public void FaceLeft(bool faceLeft)
        {
            _spriteRenderer.flipX = faceLeft != _spriteFacesLeft;
        }

        public void StartBlink(Color blinkColor)
        {
            _blinkColor = blinkColor;
            _blinkChrono = 0f;
            _isBlinking = true;
            enabled = true;
        }

        public void StartFadeAway()
        {
            if (_isFading) return;

            _spriteRenderer.sortingOrder += _fadeSortingOrderOffset;
            _fadeChrono = 0f;
            _isFading = true;
            enabled = true;
        }


        // --- Private Methods ---
        private void AdvanceEffects()
        {
            if (_isBlinking)
            {
                _blinkChrono += Time.deltaTime;
                if (_blinkChrono >= _blinkDuration) _isBlinking = false;
            }

            if (_isFading)
                _fadeChrono += Time.deltaTime;
        }

        private void ApplyColor()
        {
            // Each effect owns one channel: the blink drives RGB, the fade drives alpha.
            float blinkFactor = _isBlinking ? Mathf.PingPong(_blinkChrono / _blinkDuration * 2f, 1f) : 0f;
            float alpha = _isFading ? Mathf.Lerp(_baseColor.a, 0f, _fadeChrono / _fadeDuration) : _baseColor.a;

            Color color = Color.Lerp(_baseColor, _blinkColor, blinkFactor);
            color.a = alpha;

            _spriteRenderer.color = color;
        }
    }
}