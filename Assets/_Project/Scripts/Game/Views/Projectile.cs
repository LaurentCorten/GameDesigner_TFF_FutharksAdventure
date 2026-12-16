using FutharksAdventure.Core;
using UnityEngine;



namespace FutharksAdventure.Game
{
    /// <summary>
    /// Purely visual hatchet that flies from the thrower to the target, then destroys itself.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        // --- Private Fields ---
        // -- Serialized --
        [SerializeField] private float _projectileSpeed = 2.0f;

        // -- Received --
        private Creature _thrower;
        private Creature _target;
        private GridView _gridView;

        // -- Generated --
        private float _lerpDuration;
        private float _elapsedTime = 0;
        private Vector3 _startPosition;
        private Vector3 _endPosition;
        private Vector3 _distance;
        private SpriteRenderer _spriteRenderer;


        // --- Ctor ---
        public void Init(Creature thrower, Creature target, GridView gridView)
        {
            _thrower = GameGuard.NotNull(thrower, nameof(thrower));
            _target = GameGuard.NotNull(target, nameof(target));
            _gridView = GameGuard.NotNull(gridView, nameof(gridView));

            _startPosition = _gridView.CellToWorld(_thrower.Position);
            _endPosition = _gridView.CellToWorld(_target.Position);
            _distance = _endPosition - _startPosition;
            _lerpDuration = (_distance).magnitude / _projectileSpeed;

            // Throws are cardinal: horizontal keeps the right-facing art, vertical turns it a quarter clockwise; the flip gives the side
            bool isHorizontal = Mathf.Abs(_distance.x) >= Mathf.Abs(_distance.y);
            float zAngle = isHorizontal ? 0f : -90f;
            bool flip = isHorizontal ? _distance.x < 0f : _distance.y > 0f;

            transform.rotation = Quaternion.Euler(0f, 0f, zAngle);
            _spriteRenderer.flipX = flip;
        }


        // --- Life Cycle ---
        private void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            GameGuard.NotNull(_spriteRenderer, nameof(_spriteRenderer));
        }

        private void Update()
        {
            _elapsedTime += Time.deltaTime;
            float percentageComplete = _elapsedTime / _lerpDuration;

            transform.position = Vector3.Lerp(_startPosition, _endPosition, percentageComplete);

            if (percentageComplete >= 1) Destroy(gameObject);
        }
    }
}
