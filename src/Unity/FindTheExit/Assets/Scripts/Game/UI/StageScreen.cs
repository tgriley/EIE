using FindTheExit.Core;
using FindTheExit.Game.Audio;
using FindTheExit.Game.Level;
using FindTheExit.Game.Services;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FindTheExit.Game.UI
{
    public struct StageCallbacks
    {
        public Action MainMenu;
        public Action Quit;
        public Action<int> NextLevel;
    }

    // Plays one stage: feeds input to the session, mirrors it into the level view
    // and HUD, and handles pausing and the end-of-stage overlay.
    public sealed class StageScreen : GameScreen
    {
        private const float WeaponDrop = 150f;
        private const float WeaponBobX = 5f;
        private const float WeaponBobY = 10f;
        private const float RaisedBobReduction = 0.8f;
        private const string WonClass = "end--won";

        private readonly StageSession _session;
        private readonly LevelView _level;
        private readonly GameInput _input;
        private readonly Minimap _minimap;
        private readonly Hud _hud;
        private readonly VisualElement _weapon;
        private readonly VisualElement _whiteFlash;
        private readonly VisualElement _minimapElement;
        private readonly VisualElement _hudElement;
        private readonly VisualElement _pause;
        private readonly VisualElement _end;
        private readonly Button _resume;
        private readonly Button _nextLevel;
        private readonly Button _endMenu;
        private bool _paused;
        private bool _skipMouseLook = true;

        private bool IsEnded => _session.Outcome != StageOutcome.Playing;

        public override bool WantsCursor => _paused || IsEnded;

        public StageScreen(VisualElement canvas, VisualTreeAsset layout, GameAudio audio, GameInput input,
            StageSession session, LevelView level, StageCallbacks callbacks) : base(canvas, layout, audio)
        {
            _session = session;
            _level   = level;
            _input   = input;

            session.Player.Damaged  += audio.PlayOuch;
            session.Player.Died     += audio.PlayDeath;
            session.PickupCollected += audio.PlayPickup;
            session.FlashFired      += audio.PlayShutter;
            session.Escaped         += audio.PlayWin;

            Root.Q("world").style.backgroundImage = Background.FromRenderTexture(level.Picture);
            _weapon         = Root.Q("weapon");
            _whiteFlash     = Root.Q("white-flash");
            _minimapElement = Root.Q("minimap");
            _hudElement     = Root.Q("hud");
            _pause          = Root.Q("pause");
            _end            = Root.Q("end");
            _minimap        = new Minimap(_minimapElement, session);
            _hud            = new Hud(_hudElement, session);

            _resume = Bind("resume", () => SetPaused(false));
            Bind("pause-menu", callbacks.MainMenu);
            Bind("quit", callbacks.Quit);
            _nextLevel = Bind("next-level", () => callbacks.NextLevel(session.Player.Health));
            _endMenu = Bind("end-menu", callbacks.MainMenu);

            SetVisible(_pause, false);
            SetVisible(_end, false);
            Present(0f);
        }

        public override void Tick(float dt)
        {
            if (!IsEnded && (_input.PausePressed || (_paused && _input.CancelPressed))) SetPaused(!_paused);
            if (_paused) return;

            var wasEnded = IsEnded;
            _session.Update(dt, _input.ReadMovement(dt, !_skipMouseLook), _input.RaiseHeld, _input.ShootPressed);
            _skipMouseLook = false;

            Present(dt);
            if (IsEnded && !wasEnded) ShowEnd();
        }

        public override void OnFocusLost()
        {
            if (!IsEnded) SetPaused(true);
        }

        public override void Dispose()
        {
            _minimap.Dispose();
            _level.Dispose();
            base.Dispose();
        }

        private void Present(float dt)
        {
            _level.Sync(_session.Player);
            _minimap.Redraw();
            _hud.Tick(dt);

            var flash = _session.Flash;
            var bob = 1f - flash.RaiseAmount * RaisedBobReduction;
            var x = Mathf.Sin(_session.BobPhase * 0.5f) * WeaponBobX * bob;
            var y = Mathf.Sin(_session.BobPhase) * WeaponBobY * bob + (1f - flash.RaiseAmount) * WeaponDrop;
            _weapon.style.translate = new Translate((int)x, (int)y);
            _whiteFlash.style.opacity = flash.FlashIntensity;
        }

        private void SetPaused(bool paused)
        {
            _paused = paused;
            _skipMouseLook = true;
            SetVisible(_pause, paused);
            SetVisible(_hudElement, !paused);
            if (paused) Focus(_resume);
        }

        private void ShowEnd()
        {
            var won = _session.Outcome == StageOutcome.Escaped;
            SetVisible(_hudElement, false);
            SetVisible(_minimapElement, false);
            SetVisible(_nextLevel, won);
            SetVisible(_end, true);
            _end.EnableInClassList(WonClass, won);
            _end.Q<Label>("result").text = GameText.Get(won ? "YouEscaped" : "YouDied");
            _end.Q<Label>("time").text = won ? $"{GameText.Get("Time")}  {TimeFormat.Format(_session.Elapsed)}" : "";
            Focus(won ? _nextLevel : _endMenu);
        }
    }
}
