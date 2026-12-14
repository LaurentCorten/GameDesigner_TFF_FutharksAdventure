using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Starting stats and prefab of the player. Checked in the editor against the PlayerDto rules.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "FutharksAdventure/PlayerConfig")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Stats")]
        [SerializeField, Min(1)] private int _maxHealth = 17;
        [SerializeField, Min(0)] private int _food = 150;
        [SerializeField, Min(0)] private int _hatchets = 3;
        [SerializeField, Min(1)] private int _visionRange = 6;
        [SerializeField, Min(0)] private int _attackDamage = 4;

        [Header("Prefab")]
        [SerializeField] private EntityView _playerPrefab;


        public int MaxHealth => _maxHealth;
        public int Food => _food;
        public int Hatchets => _hatchets;
        public int VisionRange => _visionRange;
        public int AttackDamage => _attackDamage;

        public EntityView PlayerPrefab => _playerPrefab;

        private void OnValidate() => ConfigValidator.TryMap(this, () => this.ToPlayerDto(out _));
    }
}
