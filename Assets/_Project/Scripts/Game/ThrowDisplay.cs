using UnityEngine;
using FutharksAdventure.Core;



namespace FutharksAdventure.Game
{
    public class ThrowDisplay : MonoBehaviour
    {
        private Projectile _projectilePrefab;
        private EventBus _eventBus;
        private GridView _gridView;


        public void Init(Projectile projectilePrefab, EventBus eventBus, GridView gridView)
        {

            _projectilePrefab = GameGuard.NotNull(projectilePrefab, nameof(projectilePrefab));
            _gridView = GameGuard.NotNull(gridView, nameof(gridView));
            _eventBus = GameGuard.NotNull(eventBus, nameof(eventBus));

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
