using FindTheExit.Core;
using FindTheExit.Game;
using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FindTheExit.Tests
{
    // Presses virtual devices, so the bindings in the input asset are covered too.
    public class InputTests
    {
        private const int Seed = 12345;
        private const float HoldTime = 0.6f;

        private InputSettings.BackgroundBehavior _background;
        private InputSettings.EditorInputBehaviorInPlayMode _editorBehavior;
        private Keyboard _keyboard;
        private Mouse _mouse;
        private Gamepad _pad;
        private StageSession _session;

        [UnitySetUp]
        public IEnumerator StartStage()
        {
            _background = InputSystem.settings.backgroundBehavior;
            _editorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
            _pad = InputSystem.AddDevice<Gamepad>();

            yield return SceneManager.LoadSceneAsync("Game");
            yield return null;
            var director = Object.FindAnyObjectByType<GameDirector>();
            director.StartRun(Seed);
            _session = director.Session;
            yield return null;
            yield return null;
        }

        [TearDown]
        public void RemoveDevices()
        {
            InputSystem.RemoveDevice(_keyboard);
            InputSystem.RemoveDevice(_mouse);
            InputSystem.RemoveDevice(_pad);
            InputSystem.settings.backgroundBehavior = _background;
            InputSystem.settings.editorInputBehaviorInPlayMode = _editorBehavior;
        }

        [UnityTest]
        public IEnumerator ForwardKeyWalksForward()
        {
            var player = _session.Player;
            var (x, y) = (player.PosX, player.PosY);
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.W));
            yield return new WaitForSeconds(HoldTime);

            var ahead = (player.PosX - x) * player.DirX + (player.PosY - y) * player.DirY;
            Assert.That(ahead, Is.GreaterThan(1.0));
        }

        [UnityTest]
        public IEnumerator GamepadStickWalksForward()
        {
            var player = _session.Player;
            var (x, y) = (player.PosX, player.PosY);
            InputSystem.QueueStateEvent(_pad, new GamepadState { leftStick = Vector2.up });
            yield return new WaitForSeconds(HoldTime);

            var ahead = (player.PosX - x) * player.DirX + (player.PosY - y) * player.DirY;
            Assert.That(ahead, Is.GreaterThan(1.0));
        }

        [UnityTest]
        public IEnumerator MovingMouseRightTurnsRight()
        {
            var player = _session.Player;
            var (dirX, dirY) = (player.DirX, player.DirY);
            InputSystem.QueueStateEvent(_mouse, new MouseState { delta = new Vector2(200f, 0f) });
            yield return null;
            yield return null;

            Assert.AreEqual(0.3, System.Math.Asin(dirX * player.DirY - dirY * player.DirX), 0.001);
        }

        [UnityTest]
        public IEnumerator HoldingRightButtonThenLeftClickTakesPhoto()
        {
            InputSystem.QueueStateEvent(_mouse, new MouseState().WithButton(MouseButton.Right));
            yield return new WaitForSeconds(HoldTime);
            Assert.IsTrue(_session.Flash.IsReady);

            InputSystem.QueueStateEvent(_mouse,
                new MouseState().WithButton(MouseButton.Right).WithButton(MouseButton.Left));
            yield return null;
            yield return null;
            Assert.That(_session.Flash.Cooldown, Is.GreaterThan(0f));
        }

        [UnityTest]
        public IEnumerator EscapePausesAndResumes()
        {
            yield return Tap(Key.Escape);
            var paused = _session.Elapsed;
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(paused, _session.Elapsed);

            yield return Tap(Key.Escape);
            yield return new WaitForSeconds(0.2f);
            Assert.That(_session.Elapsed, Is.GreaterThan(paused));
        }

        private IEnumerator Tap(Key key)
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(key));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return null;
        }
    }
}
