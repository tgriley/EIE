using FindTheExit.Game.Audio;
using FindTheExit.Game.Services;
using System;
using UnityEngine.UIElements;

namespace FindTheExit.Game.UI
{
    // One full-screen layout on the canvas. Text written as @Key in the UXML is
    // replaced with the localised string for Key.
    public abstract class GameScreen : IDisposable
    {
        private const char KeyMarker = '@';

        private readonly GameAudio _audio;

        protected VisualElement Root { get; }

        public virtual bool WantsCursor => true;

        protected GameScreen(VisualElement canvas, VisualTreeAsset layout, GameAudio audio)
        {
            _audio = audio;
            Root = layout.Instantiate();
            Root.AddToClassList("screen");
            Root.pickingMode = PickingMode.Ignore;
            Root.Query<TextElement>().ForEach(Localise);
            canvas.Add(Root);
        }

        public virtual void Tick(float dt)
        {
        }

        public virtual void OnFocusLost()
        {
        }

        public virtual void Dispose() => Root.RemoveFromHierarchy();

        protected Button Bind(string name, Action onClick)
        {
            var button = Root.Q<Button>(name);
            button.clicked += () =>
            {
                _audio.PlayClick();
                onClick();
            };
            return button;
        }

        // Focus is what the gamepad and arrow keys move, so every menu opens with
        // its first button focused.
        protected static void Focus(VisualElement element) => element.schedule.Execute(element.Focus);

        protected static void SetVisible(VisualElement element, bool visible) =>
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        private static void Localise(TextElement element)
        {
            if (element.text.Length > 1 && element.text[0] == KeyMarker) element.text = GameText.Get(element.text[1..]);
        }
    }
}
