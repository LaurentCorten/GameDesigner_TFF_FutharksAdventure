using FutharksAdventure.Core;
using System;
using TMPro;
using UnityEngine;

namespace FutharksAdventure.Game
{
    public class DeathPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _endScoreValue;
        [SerializeField] private TextMeshProUGUI _floorReachedValue;
        [SerializeField] private TextMeshProUGUI _seedValue;

        public event Action BackToMenuRequired;

        public void Show() => gameObject.SetActive(true);

        public void Hide() => gameObject.SetActive(false);

        public void OnNextPressed() => BackToMenuRequired?.Invoke();

        public void DisplayResult(RunResultDto result)
        {
            _endScoreValue.text = result.Score.ToString();
            _floorReachedValue.text = result.FloorReached.ToString();
            _seedValue.text = result.Seed.ToString();
        }
    }
}
