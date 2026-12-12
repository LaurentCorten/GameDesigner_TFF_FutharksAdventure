using System;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// The player throws a hatchet at the target chosen by the <see cref="TargetSelector"/>.
    /// </summary>
    public class ThrowAction : GameAction
    {
        private readonly EventBus _eventBus;
        private readonly TargetSelector _targetSelector;
        private readonly DamageHandler _damageHandler;
        private readonly Player _player;
        private Creature _target;

        public ThrowAction(EventBus eventBus, TargetSelector targetSelector, DamageHandler damageHandler, Player player)
        {
            _eventBus = Guard.NotNull(eventBus, nameof(eventBus));
            _targetSelector = Guard.NotNull(targetSelector, nameof(targetSelector));
            _damageHandler = Guard.NotNull(damageHandler, nameof(damageHandler));
            _player = Guard.NotNull(player, nameof(player));
        }

        /// <summary>
        /// Also picks the target, which <see cref="Execute"/> then uses.
        /// </summary>
        public override bool CanExecute()
        {
            if (_player.Hatchets <= 0) return false;

            _target = _targetSelector.FindTarget(_player);
            if (_target is null) return false;

            return true;
        }

        protected override void Execute()
        {
            if (_target is null) throw new InvalidOperationException("Target should never be null here");

            _eventBus.Publish(new HatchetThrown(_player, _target));
            _player.ConsumeHatchet();
            _damageHandler.ApplyDamage(_target, _player.AttackDamage);
            _targetSelector.RememberTarget(_target);
            _eventBus.Publish(new HatchetsChanged(_player.Hatchets));

        }
    }
}
