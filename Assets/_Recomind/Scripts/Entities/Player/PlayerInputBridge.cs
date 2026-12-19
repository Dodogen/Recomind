using _Recomind.Scripts.EventsData;
using _Recomind.Scripts.InitableSystems;
using _Recomind.Scripts.Util;
using UnityEngine;
using UnityEngine.InputSystem;
using EventBus = _Recomind.Scripts.InitableSystems.EventBus;

namespace _Recomind.Scripts.Player
{
    public class PlayerInputBridge: MonoBehaviour
    {
        [SerializeField] private PlayerMoveController controller;

        private EventBus _bus;
        private PlayerInputActions _inputActions; // .inputactions auto-generated class

        private void OnEnable()
        {
            _bus = ServiceLocator.GetSystem<EventBus>();
            _inputActions = ServiceLocator.GetSystem<InputManager>().CurrentInput;

            _inputActions.Player.Jump.started += OnJump;
            _inputActions.Player.Move.performed += OnMove2;
            _inputActions.Player.Move.canceled += OnMoveStop2;
            _inputActions.Player.Sprint.started += OnDash;
            _inputActions.Player.Attack.started += OnMainAttack;

            _inputActions.Player.Enable();
        }

        private void OnDisable()
        {
            _inputActions.Player.Jump.started -= OnJump;
            _inputActions.Player.Move.performed -= OnMove2;
            _inputActions.Player.Move.canceled -= OnMoveStop2;
            _inputActions.Player.Sprint.started -= OnDash;
            _inputActions.Player.Attack.started -= OnMainAttack;

            _inputActions.Player.Disable();
        }

        private void OnJump(InputAction.CallbackContext ctx) 
            => _bus.Publish(new UserInputEvents.JumpRequestEvent());

        private void OnMove(InputAction.CallbackContext ctx) 
            => _bus.Publish(new UserInputEvents.MoveInputEvent(ctx.ReadValue<Vector2>()));
        private void OnMoveStop(InputAction.CallbackContext ctx) 
            => _bus.Publish(new UserInputEvents.MoveInputEvent(Vector2.zero));

        private void OnMove2(InputAction.CallbackContext ctx) 
            => controller.SetMoveInput(new UserInputEvents.MoveInputEvent(ctx.ReadValue<Vector2>()));
        private void OnMoveStop2(InputAction.CallbackContext ctx) 
            => controller.SetMoveInput(new UserInputEvents.MoveInputEvent(Vector2.zero));

        private void OnDash(InputAction.CallbackContext ctx) 
            => _bus.Publish(new UserInputEvents.DashRequestedEvent());

        private void OnMainAttack(InputAction.CallbackContext ctx)
            => _bus.Publish(new UserInputEvents.AttackRequestEvent());
    }
}