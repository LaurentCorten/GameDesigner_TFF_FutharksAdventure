using FutharksAdventure.Core;
using System;
using TMPro;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Death screen shown over the frozen floor: displays the run result, its button asks to go back to the menu.
    /// </summary>
    public class DeathPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _endScoreValue;
        [SerializeField] private TextMeshProUGUI _floorReachedValue;
        [SerializeField] private TextMeshProUGUI _seedValue;

        public event Action BackToMenuRequested;

        private void Awake()
        {
            GameGuard.NotNull(_endScoreValue, nameof(_endScoreValue));
            GameGuard.NotNull(_floorReachedValue, nameof(_floorReachedValue));
            GameGuard.NotNull(_seedValue, nameof(_seedValue));
        }

        public void Show() => gameObject.SetActive(true);

        public void Hide() => gameObject.SetActive(false);

        public void OnNextPressed() => BackToMenuRequested?.Invoke();

        public void FillResultsIn(RunResultDto result)
        {
            _endScoreValue.text = result.Score.ToString();
            _floorReachedValue.text = result.FloorReached.ToString();
            _seedValue.text = result.Seed.ToString();
        }
    }
}
