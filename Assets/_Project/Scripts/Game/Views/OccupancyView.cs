using FutharksAdventure.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Creates, moves and destroys the entity views by listening to the OccupancyMap events.
    /// </summary>
    public class OccupancyView : MonoBehaviour
    {
        // --- Private Fields ---
        private EventBus _eventBus;
        private GridView _gridView;
        private EntityView _playerPrefab;
        private IReadOnlyDictionary<string, EntityView> _enemyPrefabs;
        private Dictionary<Entity, EntityView> _entitiesAndViews = new();

        // --- Ctor ---

        /// <summary>
        /// Called for each floor: destroys the previous views and listens to the given bus.
        /// </summary>
        internal void Init(EventBus eventBus, GridView gridView, EntityView playerPrefab, IReadOnlyDictionary<string, EntityView> enemyPrefabs)
        {
            GameGuard.NotNull(eventBus, nameof(eventBus));
            GameGuard.NotNull(gridView, nameof(gridView));
            GameGuard.NotNull(playerPrefab, nameof(playerPrefab));
            GameGuard.NotNull(enemyPrefabs, nameof(enemyPrefabs));

            ClearAllViews();
            UnsubscribeToAllEvents();

            _eventBus = eventBus;
            _gridView = gridView;
            _playerPrefab = playerPrefab;
            _enemyPrefabs = enemyPrefabs;

            SubscribeToAllEvents();
        }


        // --- Life Cycle ---
        private void OnDestroy()
        {
            UnsubscribeToAllEvents();
        }

        // --- Public Methods ---
        public EntityView GetEntityView(Entity entity)
        {
            GameGuard.NotNull(entity, nameof(entity));

            EntityView entityViewGO;
            if (!_entitiesAndViews.TryGetValue(entity, out entityViewGO))
                throw new InvalidOperationException("The given entity has no registered view");
            return entityViewGO;
        }

        public void ClearAllViews()
        {
            foreach (KeyValuePair<Entity, EntityView> kvp in _entitiesAndViews)
            {
                Destroy(kvp.Value.gameObject);
            }
            _entitiesAndViews.Clear();
        }

        // --- Private Methods ---
        private void SubscribeToAllEvents()
        {
            _eventBus.Subscribe<EntityPlaced>(OnEntityPlaced);
            _eventBus.Subscribe<EntityMoved>(OnEntityMoved);
            _eventBus.Subscribe<EntityRemoved>(OnEntityRemoved);
            _eventBus.Subscribe<HatchetThrown>(OnHatchetThrown);
        }

        private void UnsubscribeToAllEvents()
        {
            _eventBus?.Unsubscribe<EntityPlaced>(OnEntityPlaced);
            _eventBus?.Unsubscribe<EntityMoved>(OnEntityMoved);
            _eventBus?.Unsubscribe<EntityRemoved>(OnEntityRemoved);
            _eventBus?.Unsubscribe<HatchetThrown>(OnHatchetThrown);
        }

        private static void FaceHorizontally(EntityView entityView, int deltaX)
        {
            // A purely vertical move keeps the current facing
            if (deltaX != 0) entityView.FaceLeft(deltaX < 0);
        }

        // -- CallBacks --
        private void OnEntityPlaced(EntityPlaced evt)
        {
            if (_entitiesAndViews.ContainsKey(evt.Entity))
                throw new InvalidOperationException("The given entity is already linked to an instantiated view!");

            EntityView entityViewGO;

            if (evt.Entity is Player)
            { entityViewGO = Instantiate(_playerPrefab); }
            else if (evt.Entity is Enemy enemy)
            {
                EntityView prefab;
                if (!_enemyPrefabs.TryGetValue(enemy.Name, out prefab))
                    throw new InvalidOperationException("The placed enemy's archetype has no prefab in the list!");
                entityViewGO = Instantiate(prefab);
            }
            else
                throw new InvalidOperationException("Unknown entity type");

            Vector3 entityWorldPosition = _gridView.CellToWorld(evt.GridPosition);
            entityViewGO.SetPosition(entityWorldPosition);

            _entitiesAndViews.Add(evt.Entity, entityViewGO);
        }

        private void OnEntityMoved(EntityMoved evt)
        {
            EntityView entityViewGO;

            if (!_entitiesAndViews.TryGetValue(evt.Entity, out entityViewGO))
                throw new InvalidOperationException("The given entity has no linked view!");

            Vector3 entityWorldPosition = _gridView.CellToWorld(evt.To);
            entityViewGO.SetPosition(entityWorldPosition);
            FaceHorizontally(entityViewGO, evt.To.X - evt.From.X);
        }

        private void OnEntityRemoved(EntityRemoved evt)
        {
            EntityView entityViewGO;

            if (!_entitiesAndViews.TryGetValue(evt.Entity, out entityViewGO))
                throw new InvalidOperationException("The given entity has no linked view!");

            _entitiesAndViews.Remove(evt.Entity);
            entityViewGO.StartFadeAway();
        }
        
        private void OnHatchetThrown(HatchetThrown evt)
        {
            EntityView throwerView = GetEntityView(evt.Thrower);
            FaceHorizontally(throwerView, evt.Target.Position.X - evt.Thrower.Position.X);
        }
    }
}
