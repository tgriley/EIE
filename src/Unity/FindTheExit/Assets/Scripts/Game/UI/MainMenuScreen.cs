using FindTheExit.Game.Audio;
using System;
using UnityEngine.UIElements;

namespace FindTheExit.Game.UI
{
    public sealed class MainMenuScreen : GameScreen
    {
        public MainMenuScreen(VisualElement canvas, VisualTreeAsset layout, GameAudio audio,
            Action onStart, Action onSettings, Action onExit) : base(canvas, layout, audio)
        {
            Focus(Bind("start", onStart));
            Bind("settings", onSettings);
            Bind("exit", onExit);
        }
    }
}
