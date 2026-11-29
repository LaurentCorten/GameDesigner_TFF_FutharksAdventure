


using System;
using System.Collections.Generic;

namespace FutharksAdventure.Core
{
    public class TurnManager
    {
        private readonly Player _player;
        private readonly IntentResolver _resolver;
        private readonly EventBus _eventBus;
        private readonly DamageHandler _damageHandler;

        private List<EnemyBrain> _inMapNpcs = new List<EnemyBrain>();

        public TurnManager(Player player, IntentResolver resolver, EventBus eventBus, DamageHandler damageHandler)
        {
            if (player is null)
                throw new ArgumentNullException(nameof(player));
            if (resolver is null)
                throw new ArgumentNullException(nameof(resolver));
            if (eventBus is null)
                throw new ArgumentNullException(nameof(eventBus));
            if (damageHandler is null)
                throw new ArgumentNullException(nameof(damageHandler));

            _player = player;
            _resolver = resolver;
            _eventBus = eventBus;
            _damageHandler = damageHandler;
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
                if (enemyBrain.Self.IsDead)
                    continue;

                HandleEnemyAction(enemyBrain);
            }

            // TODO: Clean _inMapNpcs des deads sur le tour
            _eventBus.Publish(new TurnResolved());
        }

        private bool HandleEnemyAction(EnemyBrain enemyBrain)
        {
            if (enemyBrain is null) throw new ArgumentNullException(nameof(enemyBrain));

            GameAction action = enemyBrain.Decide();
            action.TryExecute();

            return true;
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
