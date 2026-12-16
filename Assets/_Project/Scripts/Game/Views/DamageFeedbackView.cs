using FutharksAdventure.Core;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Shows the health changes of creatures: a floating value above the creature and a blink of its view.
    /// </summary>
    public class DamageFeedbackView : MonoBehaviour
    {
        // --- Private Fields ---
        [SerializeField] private Color _damageColor;
        [SerializeField] private Color _neutralColor;

        private EventBus _eventBus;
        private GridView _gridView;
        private OccupancyView _occupancyView;
        private FloatingText _floatingTextPrefab;


        // --- Ctor ---
        internal void Init(EventBus eventBus, GridView gridView, OccupancyView occupancyView, FloatingText floatingTextPrefab)
        {
            GameGuard.NotNull(eventBus, nameof(eventBus));
            GameGuard.NotNull(gridView, nameof(gridView));
            GameGuard.NotNull(occupancyView, nameof(occupancyView));
            GameGuard.NotNull(floatingTextPrefab, nameof(floatingTextPrefab));

            _eventBus?.Unsubscribe<HealthChanged>(OnHealthChanged);

            _eventBus = eventBus;
            _gridView = gridView;
            _occupancyView = occupancyView;
            _floatingTextPrefab = floatingTextPrefab;

            _eventBus.Subscribe<HealthChanged>(OnHealthChanged);
        }


        // --- Life Cycle ---
        private void OnDestroy()
        {
            _eventBus?.Unsubscribe<HealthChanged>(OnHealthChanged);
        }


        // --- Private Methods ---
        // -- CallBacks --
        private void OnHealthChanged(HealthChanged evt)
        {
            Color color = evt.Amount < 0 ? _damageColor : _neutralColor;

            FloatingText floatingText = Instantiate(_floatingTextPrefab);
            floatingText.Init(_gridView.CellToWorld(evt.Creature.Position), color, evt.Amount.ToString());

            EntityView entityView = _occupancyView.GetEntityView(evt.Creature);
            entityView.StartBlink(_damageColor);
        }
    }
}
