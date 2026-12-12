using System;
using System.Collections.Generic;
using System.Linq;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Runs a full turn: player action, then turn cost (1 food, or 1 HP when starving),
    /// then each enemy in list order, then <see cref="TurnResolved"/>.
    /// </summary>
    public class TurnManager
    {
        private readonly Player _player;
        private readonly IntentResolver _resolver;
        private readonly EventBus _eventBus;
        private readonly DamageHandler _damageHandler;

        private List<EnemyBrain> _inMapNpcs;

        public TurnManager(Player player, IntentResolver resolver, EventBus eventBus, DamageHandler damageHandler, IReadOnlyList<EnemyBrain> enemyBrains)
        {
            _player = Guard.NotNull(player, nameof(player));
            _resolver = Guard.NotNull(resolver, nameof(resolver));
            _eventBus = Guard.NotNull(eventBus, nameof(eventBus));
            _damageHandler = Guard.NotNull(damageHandler, nameof(damageHandler));
            _inMapNpcs = Guard.NotNull(enemyBrains, nameof(enemyBrains)).ToList();
        }

        /// <summary>
        /// Moves or attacks in that direction. Returns false if refused: no turn is spent.
        /// </summary>
        public bool SubmitMove(Direction direction)
        {
            if (_player.IsDead)
                return false;

            GameAction action = _resolver.ResolveMove(_player, direction);

            if (!action.TryExecute())
                return false;

            ExecuteTurn();

            return true;
        }

        /// <summary>
        /// Throws a hatchet. Returns false if refused: no turn is spent.
        /// </summary>
        public bool SubmitThrow()
        {
            if (_player.IsDead)
                return false;

            GameAction action = _resolver.ResolveThrow(_player);

            if (!action.TryExecute())
                return false;

            ExecuteTurn();

            return true;
        }

        private void ExecuteTurn()
        {
            ConsumeTurnCost();

            foreach (EnemyBrain enemyBrain in _inMapNpcs)
            {
                if (_player.IsDead) break;
                if (enemyBrain.Self.IsDead)
                    continue;

                HandleEnemyAction(enemyBrain);
            }

            _inMapNpcs.RemoveAll(brain => brain.Self.IsDead);

            //! Dev note: keep this publish as the very last action of the turn!
            _eventBus.Publish(new TurnResolved());
        }

        private void HandleEnemyAction(EnemyBrain enemyBrain)
        {
            Guard.NotNull(enemyBrain, nameof(enemyBrain));

            GameAction action = enemyBrain.Decide();

            if (!action.TryExecute())
                throw new InvalidOperationException($"An enemy action failed, which should not be possible. Position: ({enemyBrain.Self.Position.X},{enemyBrain.Self.Position.Y})");
        }

        private void ConsumeTurnCost()
        {
            if (_player.TryConsumeFood())
                _eventBus.Publish(new FoodChanged(_player.Food));
            else
                _damageHandler.ApplyDamage(_player, 1);
        }
    }
}
