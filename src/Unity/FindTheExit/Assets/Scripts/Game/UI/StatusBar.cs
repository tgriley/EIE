using UnityEngine.UIElements;

namespace FindTheExit.Game.UI
{
    // A HUD bar. Its width follows the buffed stat, so upgrades show: bigger
    // health and stamina pools widen it, a faster flash cooldown narrows it.
    public sealed class StatusBar
    {
        private const float BaseWidth = 160f;
        private const string LowClass = "bar--low";

        private readonly VisualElement _root;
        private readonly VisualElement _fill;
        private readonly Label _value;
        private readonly float _highThreshold;

        public StatusBar(VisualElement root, double widthScale, float highThreshold = 1f)
        {
            _root          = root;
            _fill          = root.Q("fill");
            _value         = root.Q<Label>("value");
            _highThreshold = highThreshold;
            root.Q("track").style.width = (int)(BaseWidth * widthScale);
        }

        public void Show(float fraction, string value)
        {
            _fill.style.width = Length.Percent(fraction * 100f);
            _root.EnableInClassList(LowClass, fraction < _highThreshold);
            _value.text = value;
        }
    }
}
