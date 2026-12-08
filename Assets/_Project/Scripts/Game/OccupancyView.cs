using FutharksAdventure.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutharksAdventure.Game
{
    public class OccupancyView : MonoBehaviour
    {
        private EventBus _eventBus;
        private GridView _gridView;
        private EntityView _playerPrefab;
        private IReadOnlyDictionary<string, EntityView> _enemyPrefabs;
        private Dictionary<Entity, EntityView> _entitiesAndViews = new();

        // --- Ctor ---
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
        

        // --- LifeCycle ---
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
                throw new InvalidOperationException("L'entitée fournie n'a pas de vue référencée");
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
        }

        private void UnsubscribeToAllEvents()
        {
            _eventBus?.Unsubscribe<EntityPlaced>(OnEntityPlaced);
            _eventBus?.Unsubscribe<EntityMoved>(OnEntityMoved);
            _eventBus?.Unsubscribe<EntityRemoved>(OnEntityRemoved);
        }


        // --- Callbacks ---
        private void OnEntityPlaced(EntityPlaced evt)
        {
            if (_entitiesAndViews.ContainsKey(evt.Entity))
                throw new InvalidOperationException("L'entitée référencée est déjà associée à un GO instancié !");

            EntityView entityViewGO;

            if (evt.Entity is Player)
            { entityViewGO = Instantiate(_playerPrefab); }
            else if (evt.Entity is Enemy enemy)
            {
                EntityView prefab;
                if (!_enemyPrefabs.TryGetValue(enemy.Name, out prefab))
                    throw new InvalidOperationException("L'archétype de l'entitée placée n'est pas référencé dans la liste de préfabs !");
                entityViewGO = Instantiate(prefab);
            }
            else
                throw new InvalidOperationException("Type de l'entité non reconnu");

            Vector3 entityWorldPosition = _gridView.CellToWorld(evt.GridPosition);
            entityViewGO.SetPosition(entityWorldPosition);

            _entitiesAndViews.Add(evt.Entity, entityViewGO);
        }

        private void OnEntityMoved(EntityMoved evt)
        {
            EntityView entityViewGO;

            if (!_entitiesAndViews.TryGetValue(evt.Entity, out entityViewGO))
                throw new InvalidOperationException("L'entitée référencée n'a pas de GO associé !");

            Vector3 entityWorldPosition = _gridView.CellToWorld(evt.To);
            entityViewGO.SetPosition(entityWorldPosition);
        }

        private void OnEntityRemoved(EntityRemoved evt)
        {
            EntityView entityViewGO;

            if (!_entitiesAndViews.TryGetValue(evt.Entity, out entityViewGO))
                throw new InvalidOperationException("L'entitée référencée n'a pas de GO associé !");

            Destroy(entityViewGO.gameObject);
            _entitiesAndViews.Remove(evt.Entity);
        }
    }
}
