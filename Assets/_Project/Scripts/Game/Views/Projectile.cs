using FutharksAdventure.Core;
using UnityEngine;



namespace FutharksAdventure.Game
{
    public class Projectile : MonoBehaviour
    {
        private Creature _thrower;
        private Creature _target;
        private GridView _gridView;


        private Vector3 _startPosition;
        private Vector3 _endPosition;
        private Vector3 _distance;
        [SerializeField] private float _projectileSpeed = 2.0f;
        private float _lerpDuration;
        private float _elapsedTime = 0;


        public void Init(Creature thrower, Creature target, GridView gridView)
        {
            _thrower = GameGuard.NotNull(thrower, nameof(thrower));
            _target = GameGuard.NotNull(target, nameof(target));
            _gridView = GameGuard.NotNull(gridView, nameof(gridView));

            _startPosition = _gridView.CellToWorld(_thrower.Position);
            _endPosition = _gridView.CellToWorld(_target.Position);
            _distance = _endPosition - _startPosition;
            _lerpDuration = (_distance).magnitude / _projectileSpeed;

            transform.rotation = Quaternion.LookRotation(Vector3.forward, _distance.normalized);
        }


        // Update is called once per frame
        void Update()
        {
            _elapsedTime += Time.deltaTime;
            float percentageComplete = _elapsedTime / _lerpDuration;

            transform.position = Vector3.Lerp(_startPosition, _endPosition, percentageComplete);

            if (percentageComplete >= 1) Destroy(gameObject);
        }
    }
}
