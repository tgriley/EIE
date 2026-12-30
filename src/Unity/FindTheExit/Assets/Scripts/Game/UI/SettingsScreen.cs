using FindTheExit.Game.Audio;
using FindTheExit.Game.Services;
using System;
using UnityEngine.UIElements;

namespace FindTheExit.Game.UI
{
    public sealed class SettingsScreen : GameScreen
    {
        private const string OnClass = "toggle-value--on";

        private readonly GameState _state;
        private readonly GameInput _input;
        private readonly Action _onBack;
        private readonly Label _soundValue;
        private readonly Label _fullscreenValue;
        private readonly Button _reset;
        private readonly Button _confirm;
        private readonly VisualElement _confirmRow;
        private bool _confirming;

        public SettingsScreen(VisualElement canvas, VisualTreeAsset layout, GameAudio audio, GameInput input,
            GameState state, Action<bool> setFullscreen, Action onBack) : base(canvas, layout, audio)
        {
            _state  = state;
            _input  = input;
            _onBack = onBack;

            Focus(Bind("sound", () =>
            {
                state.ToggleMute();
                Refresh();
            }));
            Bind("fullscreen", () =>
            {
                state.ToggleFullscreen();
                setFullscreen(state.IsFullscreen);
                Refresh();
            });
            _reset = Bind("reset", () => SetConfirming(true));
            _confirm = Bind("confirm", () =>
            {
                state.ResetProgress();
                SetConfirming(false);
            });
            Bind("cancel", () => SetConfirming(false));
            Bind("back", onBack);

            _confirmRow      = Root.Q("confirm-row");
            _soundValue      = Root.Q<Label>("sound-value");
            _fullscreenValue = Root.Q<Label>("fullscreen-value");
            Refresh();
        }

        public override void Tick(float dt)
        {
            if (!_input.CancelPressed) return;
            if (_confirming) SetConfirming(false);
            else _onBack();
        }

        private void SetConfirming(bool confirming)
        {
            _confirming = confirming;
            SetVisible(_reset, !confirming);
            SetVisible(_confirmRow, confirming);
            Focus(confirming ? _confirm : _reset);
        }

        private void Refresh()
        {
            ShowValue(_soundValue, !_state.MuteSound);
            ShowValue(_fullscreenValue, _state.IsFullscreen);
        }

        private static void ShowValue(Label label, bool on)
        {
            label.text = GameText.Get(on ? "On" : "Off");
            label.EnableInClassList(OnClass, on);
        }
    }
}
