using FutharksAdventure.Core;
using UnityEngine;
using UnityEngine.InputSystem;


namespace FutharksAdventure.Game
{
    /// <summary>
    /// Turns the Gameplay input actions into submissions to the current floor's <see cref="TurnManager"/>.
    /// </summary>
    public class InputController : FutharksInputMap.IGameplayActions
    {
        // --- Private Fields ---
        private readonly FutharksInputMap _inputActions;
        private TurnManager _turnManager;


        // --- Ctor ---
        public InputController(FutharksInputMap inputActions)
        {
            GameGuard.NotNull(inputActions, nameof(inputActions));
            _inputActions = inputActions;
        }

        // --- Public Methods ---
        public void Enable()
        {
            _inputActions.Gameplay.AddCallbacks(this);
            _inputActions.Gameplay.Enable();
        }

        public void Disable()
        {
            _inputActions.Gameplay.Disable();
            _inputActions.Gameplay.RemoveCallbacks(this);
        }

        /// <summary>
        /// Must be called for each new floor, before the first input.
        /// </summary>
        public void SetTurnManagerRef(TurnManager turnManager)
        {
            GameGuard.NotNull(turnManager, nameof(turnManager));
            _turnManager = turnManager;
        }

        // -- Input CallBacks (IGameplayActions) --
        public void OnMove(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;

            Vector2 moveDir = context.ReadValue<Vector2>();

            // Only pure cardinal inputs are kept: diagonals are ignored
            Direction? direction = (moveDir.x, moveDir.y) switch
            {
                (0f, 1f) => Direction.North,
                (1f, 0f) => Direction.East,
                (0f, -1f) => Direction.South,
                (-1f, 0f) => Direction.West,
                _ => null
            };

            if (direction == null)
                return;
            _turnManager.SubmitMove(direction.Value);
        }

        public void OnRangedAttack(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;

            _turnManager.SubmitThrow();
        }
    }
}
