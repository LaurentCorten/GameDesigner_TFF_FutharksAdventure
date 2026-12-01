using FutharksAdventure.Core;
using UnityEngine;


namespace FutharksAdventure.Game
{
    public class EntityView : MonoBehaviour
    {

        private Entity _entity;
        private EventBus _eventBus;
        private GridView _gridView;

        //--- Ctor -------------
        public void Init(Entity entity, EventBus eventBus, GridView gridView)
        {
            _entity = GameGuard.NotNull(entity, nameof(entity));
            _eventBus = GameGuard.NotNull(eventBus, nameof(eventBus));
            _gridView = GameGuard.NotNull(gridView, nameof(gridView));

            _eventBus.Subscribe<EntityMoved>(OnEntityMoved);
            _eventBus.Subscribe<EnemyDied>(OnEnemyDied);
            SetPosition();
        }

        //--- Life Cycle --------
        private void OnEnable()
        {
            _eventBus?.Subscribe<EntityMoved>(OnEntityMoved);
            _eventBus?.Subscribe<EnemyDied>(OnEnemyDied);
            SetPosition();
        }
        private void OnDisable()
        {
            _eventBus?.Unsubscribe<EnemyDied>(OnEnemyDied);
            _eventBus?.Unsubscribe<EntityMoved>(OnEntityMoved);
        }

        //--- Specific Methods --
        private void OnEntityMoved(EntityMoved evt)
        {
            if(evt.Entity == _entity)
                SetPosition();
        }

        private void OnEnemyDied(EnemyDied evt) // TEMPORARY
        {
            if (evt.Enemy == _entity)
                Destroy(gameObject);
        }

        private void SetPosition()
        {
            if (_entity == null || _gridView == null)
                return;

            transform.position = _gridView.CellToWorld(_entity.Position);
        }
    }
}
