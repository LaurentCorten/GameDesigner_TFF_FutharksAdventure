using System;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Melee attack of a creature on an adjacent creature.
    /// </summary>
    public class AttackAction : GameAction
    {
        private readonly GridPosition _fromPosition;
        private readonly GridPosition _toPosition;
        private readonly DamageHandler _damageHandler;
        private readonly Creature _attackingCreature;
        private readonly Creature _targetCreature;

        public AttackAction(DamageHandler damageHandler, Creature attackingCreature, Creature targetCreature, GridPosition fromPosition, GridPosition toPosition)
        {
            Guard.NotNull(attackingCreature, nameof(attackingCreature));
            Guard.NotNull(targetCreature, nameof(targetCreature));
            Guard.NotNull(damageHandler, nameof(damageHandler));

            _damageHandler = damageHandler;
            _attackingCreature = attackingCreature;
            _targetCreature = targetCreature;
            _fromPosition = fromPosition;
            _toPosition = toPosition;
        }

        /// <summary>
        /// Refused (false) if the target is already dead.
        /// </summary>
        /// <exception cref="InvalidOperationException">A creature has moved since the action was created: outdated action.</exception>
        public override bool CanExecute()
        {
            if (_attackingCreature.Position != _fromPosition)
                throw new InvalidOperationException("The starting position is no longer valid");
            if (_targetCreature.Position != _toPosition)
                throw new InvalidOperationException("The target position is no longer valid");
            if (_targetCreature.IsDead)
                return false;

            return true;
        }

        protected override void Execute()
        {
            if (_targetCreature.IsDead)
                throw new InvalidOperationException("The target is already dead, the attack should not have been run again");

            int damage = _attackingCreature.AttackDamage; //TEMPORARY -> will be reduced by the target's defense later
            _damageHandler.ApplyDamage(_targetCreature, damage);
        }
    }
}
