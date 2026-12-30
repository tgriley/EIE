using FindTheExit.Core;
using FindTheExit.Core.Entities;
using FindTheExit.Core.World;
using FindTheExit.Game.Audio;
using FindTheExit.Game.Level;
using FindTheExit.Game.Services;
using FindTheExit.Game.UI;
using System;
using UnityEngine;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;
using Random = System.Random;

namespace FindTheExit.Game
{
    // The one behaviour in the scene. Owns the shared services and the current
    // screen, and wires menu -> stage -> buff pick -> next stage.
    public sealed class GameDirector : MonoBehaviour
    {
        private const int WindowWidth = 1920;
        private const int WindowHeight = 1080;

        [SerializeField] private GameAssets _assets;
        [SerializeField] private UIDocument _document;
        [SerializeField] private Camera _playerCamera;
        [SerializeField] private AudioSource _audioSource;

        private GameAudio _audio;
        private GameInput _input;
        private GameState _state;
        private VisualElement _canvas;
        private GameScreen _screen;

        public StageSession Session { get; private set; }

        private void Start()
        {
            _audio  = new GameAudio(_audioSource);
            _input  = new GameInput(_assets.Input);
            _state  = new GameState(GameState.DefaultPath);
            _canvas = _document.rootVisualElement.Q("canvas");
            _playerCamera.aspect = GridSpace.ViewAspect;
            if (_state.IsFullscreen) SetFullscreen(true);
            ShowMainMenu();
        }

        private void Update()
        {
            _screen.Tick(Time.deltaTime);
            var wantsCursor = _screen.WantsCursor;
            Cursor.visible = wantsCursor;
            Cursor.lockState = wantsCursor ? CursorLockMode.None : CursorLockMode.Locked;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) _screen?.OnFocusLost();
        }

        private void OnDestroy()
        {
            _screen?.Dispose();
            _input?.Dispose();
        }

        public void ShowMainMenu() => Show(() => new MainMenuScreen(_canvas, _assets.Layouts.MainMenu, _audio,
            () => StartRun(new Random().Next()), ShowSettings, Quit));

        public void ShowSettings() => Show(() => new SettingsScreen(_canvas, _assets.Layouts.Settings, _audio, _input,
            _state, SetFullscreen, ShowMainMenu));

        // Stage N of a run is always the same map for the same seed.
        public void StartRun(int seed)
        {
            var buffs = new PlayerBuffs();
            StartStage(0, seed, buffs.MaxHealth, buffs);
        }

        public void ShowBuffSelect(int health, PlayerBuffs buffs, Action<int> onContinue) =>
            Show(() => new BuffSelectScreen(_canvas, _assets.Layouts.BuffSelect, _audio, buffs, health, onContinue));

        private void StartStage(int stage, int seed, int health, PlayerBuffs buffs)
        {
            var map = MapGenerator.Generate(stage, unchecked(seed + stage));
            var session = new StageSession(stage, map, health, buffs);
            session.Escaped += () => _state.RecordStagesCompleted(stage + 1);

            var callbacks = new StageCallbacks
            {
                MainMenu  = ShowMainMenu,
                Quit      = Quit,
                NextLevel = left => ShowBuffSelect(left, buffs, next => StartStage(stage + 1, seed, next, buffs))
            };
            Show(() => new StageScreen(_canvas, _assets.Layouts.Stage, _audio, _input, session,
                new LevelView(_assets, _playerCamera, map, session.Enemies, session.Pickup, buffs.SightRange),
                callbacks));
            Session = session;
        }

        private void Show(Func<GameScreen> create)
        {
            _screen?.Dispose();
            Session = null;
            _screen = create();
        }

        private static void SetFullscreen(bool fullscreen)
        {
            if (fullscreen)
            {
                var display = Screen.currentResolution;
                Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
            }
            else
            {
                Screen.SetResolution(WindowWidth, WindowHeight, FullScreenMode.Windowed);
            }
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
