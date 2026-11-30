using System;
using System.Collections.Generic;
using System.Linq;



namespace FutharksAdventure.Core
{
    public class TurnManager
    {
        private readonly Player _player;
        private readonly IntentResolver _resolver;
        private readonly EventBus _eventBus;
        private readonly DamageHandler _damageHandler;

        private List<EnemyBrain> _inMapNpcs;

        public TurnManager(Player player, IntentResolver resolver, EventBus eventBus, DamageHandler damageHandler, IReadOnlyList<EnemyBrain> enemyBrains)
        {
            Guard.NotNull(player, nameof(player));
            Guard.NotNull(resolver, nameof(resolver));
            Guard.NotNull(eventBus, nameof(eventBus));
            Guard.NotNull(damageHandler, nameof(damageHandler));
            Guard.NotNull(enemyBrains, nameof(enemyBrains));

            _player = player;
            _resolver = resolver;
            _eventBus = eventBus;
            _damageHandler = damageHandler;
            _inMapNpcs = enemyBrains.ToList();

        }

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
            _eventBus.Publish(new TurnResolved());
        }

        private void HandleEnemyAction(EnemyBrain enemyBrain)
        {
            Guard.NotNull(enemyBrain, nameof(enemyBrain));

            GameAction action = enemyBrain.Decide();

            if (!action.TryExecute())
                throw new InvalidOperationException($"Le TryExecute Enemy a échoué, ça ne devrait pas être possible. Position : ({enemyBrain.Self.Position.X},{enemyBrain.Self.Position.Y})");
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
