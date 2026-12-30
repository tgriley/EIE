using FindTheExit.Core.Entities;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInput = FindTheExit.Core.Entities.PlayerInput;

namespace FindTheExit.Game
{
    // Turns the bindings in FindTheExit.inputactions into the game's actions.
    public sealed class GameInput : IDisposable
    {
        private const float MoveThreshold = 0.2f;
        private const float MouseRadiansPerPixel = 0.0015f;
        private const float StickRadiansPerSecond = 4.5f;

        private readonly InputActionAsset _asset;
        private readonly InputAction _move;
        private readonly InputAction _turn;
        private readonly InputAction _look;
        private readonly InputAction _lookStick;
        private readonly InputAction _sprint;
        private readonly InputAction _raise;
        private readonly InputAction _shoot;
        private readonly InputAction _pause;
        private readonly InputAction _cancel;

        public bool RaiseHeld => _raise.IsPressed();
        public bool ShootPressed => _shoot.WasPressedThisFrame();
        public bool PausePressed => _pause.WasPressedThisFrame();
        public bool CancelPressed => _cancel.WasPressedThisFrame();

        public GameInput(InputActionAsset asset)
        {
            _asset     = asset;
            _move      = asset.FindAction("Gameplay/Move", true);
            _turn      = asset.FindAction("Gameplay/Turn", true);
            _look      = asset.FindAction("Gameplay/Look", true);
            _lookStick = asset.FindAction("Gameplay/Look Stick", true);
            _sprint    = asset.FindAction("Gameplay/Sprint", true);
            _raise     = asset.FindAction("Gameplay/Raise Camera", true);
            _shoot     = asset.FindAction("Gameplay/Take Photo", true);
            _pause     = asset.FindAction("Gameplay/Pause", true);
            _cancel    = asset.FindAction("Menu/Back", true);
            asset.Enable();
        }

        public PlayerInput ReadMovement(float dt, bool mouseLook)
        {
            var move = _move.ReadValue<Vector2>();
            var turn = _turn.ReadValue<float>();
            var mouse = mouseLook ? _look.ReadValue<float>() * MouseRadiansPerPixel : 0f;
            var stick = _lookStick.ReadValue<float>();
            if (Mathf.Abs(stick) <= MoveThreshold) stick = 0f;

            return new PlayerInput
            {
                MoveForward = move.y > MoveThreshold,
                MoveBack    = move.y < -MoveThreshold,
                StrafeLeft  = move.x < -MoveThreshold,
                StrafeRight = move.x > MoveThreshold,
                TurnLeft    = turn < 0f,
                TurnRight   = turn > 0f,
                Running     = _sprint.IsPressed(),
                LookRadians = mouse + stick * StickRadiansPerSecond * dt
            };
        }

        public void Dispose() => _asset.Disable();
    }
}
