using FutharksAdventure.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace FutharksAdventure.Game
{
    public class PlayerStatsDisplay : MonoBehaviour
    {
        [SerializeField] private Slider _healthBar;
        [SerializeField] private TextMeshProUGUI _healthCounter;
        [SerializeField] private TextMeshProUGUI _foodCounter;
        [SerializeField] private TextMeshProUGUI _hatchetsCounter;


        private EventBus _eventBus;
        private Player _player;

        public void Init(EventBus eventBus, Player player)
        {
            GameGuard.NotNull(_healthBar, nameof(_healthBar));
            GameGuard.NotNull(_healthCounter, nameof(_healthCounter));
            GameGuard.NotNull(_foodCounter, nameof(_foodCounter));
            GameGuard.NotNull(_hatchetsCounter, nameof(_hatchetsCounter));

            _player = GameGuard.NotNull(player, nameof(player));
            _eventBus = GameGuard.NotNull(eventBus, nameof(eventBus));
            
            _eventBus.Subscribe<TurnResolved>(OnTurnResolved);

            UpdatePlayerStatsDisplay();
        }

        private void OnDestroy()
        {
            _eventBus?.Unsubscribe<TurnResolved>(OnTurnResolved);
        }

        //--- CallBacks --
        private void OnTurnResolved(TurnResolved resolved)
        {
            UpdatePlayerStatsDisplay();
        }

        public void UpdatePlayerStatsDisplay()
        {
            _healthBar.maxValue = _player.MaxHealth;
            _healthBar.value = _player.CurrentHealth;
            _healthCounter.text = $"{_player.CurrentHealth}/{_player.MaxHealth}";
            _foodCounter.text = _player.Food.ToString();
            _hatchetsCounter.text = _player.Hatchets.ToString();
        }
    }
}