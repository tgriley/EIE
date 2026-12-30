using FindTheExit.Core;
using FindTheExit.Core.Entities;
using FindTheExit.Game.Services;
using UnityEngine;
using UnityEngine.UIElements;

namespace FindTheExit.Game.UI
{
    // Status bars, timer, the fading controls hint and the red damage flash. The
    // objective and crosshair are static parts of the layout.
    public sealed class Hud
    {
        private const float ControlsHintDuration = 12f;
        private const float ControlsHintFade = 3f;
        private const float HurtOpacity = 0.7f;
        private const float HealthHighThreshold = 0.5f;

        private readonly StageSession _session;
        private readonly StatusBar _health;
        private readonly StatusBar _sprint;
        private readonly StatusBar _flash;
        private readonly Label _timer;
        private readonly VisualElement _controls;
        private readonly VisualElement _hurt;
        private float _controlsTimer = ControlsHintDuration;

        public Hud(VisualElement root, StageSession session)
        {
            _session = session;
            var buffs = session.Buffs;
            _health   = new StatusBar(root.Q("health-bar"), Scale(BuffType.MaxHealth, buffs), HealthHighThreshold);
            _sprint   = new StatusBar(root.Q("sprint-bar"), Scale(BuffType.MaxStamina, buffs));
            _flash    = new StatusBar(root.Q("flash-bar"), Scale(BuffType.CameraCooldown, buffs));
            _timer    = root.Q<Label>("timer");
            _controls = root.Q("controls");
            _hurt     = root.Q("hurt");
        }

        public void Tick(float dt)
        {
            var player = _session.Player;
            var flash = _session.Flash;

            _health.Show(player.Health / (float)player.MaxHealth, player.Health.ToString());
            _sprint.Show(player.SprintStamina / player.SprintMax,
                player.SprintStamina >= player.SprintMax ? GameText.Get("Ready") : $"{player.SprintStamina:F1}s");
            _flash.Show(flash.ChargeFraction,
                flash.ChargeFraction >= 1f ? GameText.Get("Ready") : $"{flash.Cooldown:F1}s");

            _timer.text = TimeFormat.Format(_session.Elapsed);
            _controlsTimer -= dt;
            _controls.style.opacity = Mathf.Clamp01(_controlsTimer / ControlsHintFade);
            _hurt.style.opacity = Mathf.Clamp01(player.HurtTimer / Player.HurtDuration) * HurtOpacity;
        }

        private static double Scale(BuffType type, PlayerBuffs buffs) => buffs.Value(type) / PlayerBuffs.BaseValue(type);
    }
}
