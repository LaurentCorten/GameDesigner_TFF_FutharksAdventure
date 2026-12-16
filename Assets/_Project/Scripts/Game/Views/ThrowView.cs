using FutharksAdventure.Core;
using UnityEngine;



namespace FutharksAdventure.Game
{
    /// <summary>
    /// Spawns a <see cref="Projectile"/> each time a hatchet is thrown.
    /// </summary>
    public class ThrowView : MonoBehaviour
    {
        private Projectile _projectilePrefab;
        private EventBus _eventBus;
        private GridView _gridView;


        public void Init(EventBus eventBus, GridView gridView, Projectile projectilePrefab)
        {
            GameGuard.NotNull(projectilePrefab, nameof(projectilePrefab));
            GameGuard.NotNull(gridView, nameof(gridView));
            GameGuard.NotNull(eventBus, nameof(eventBus));

            _eventBus?.Unsubscribe<HatchetThrown>(OnHatchetThrown);

            _projectilePrefab = projectilePrefab;
            _gridView = gridView;
            _eventBus = eventBus;

            _eventBus.Subscribe<HatchetThrown>(OnHatchetThrown);
        }

        private void OnDestroy()
        {
            _eventBus?.Unsubscribe<HatchetThrown>(OnHatchetThrown);
        }

        private void OnHatchetThrown(HatchetThrown evtContent)
        {
            Projectile projectile = Instantiate(_projectilePrefab);
            projectile.Init(evtContent.Thrower, evtContent.Target, _gridView);
        }
    }
}
