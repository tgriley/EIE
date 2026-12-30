using FindTheExit.Core.Entities;
using FindTheExit.Game.Audio;
using FindTheExit.Game.Services;
using System;
using UnityEngine.UIElements;
using Random = System.Random;

namespace FindTheExit.Game.UI
{
    // Between stages: pick one of three random buffs, or skip. The pick is applied
    // to the run's PlayerBuffs, then the next stage starts with the given health.
    public sealed class BuffSelectScreen : GameScreen
    {
        private const int ChoiceCount = 3;
        private const int StatsPerColumn = 4;

        private readonly PlayerBuffs _buffs;
        private readonly int _health;
        private readonly Action<int> _onContinue;

        public BuffSelectScreen(VisualElement canvas, VisualTreeAsset layout, GameAudio audio,
            PlayerBuffs buffs, int health, Action<int> onContinue) : base(canvas, layout, audio)
        {
            _buffs      = buffs;
            _health     = health;
            _onContinue = onContinue;

            var choices = PlayerBuffs.RollChoices(ChoiceCount, new Random());
            for (var i = 0; i < ChoiceCount; i++)
            {
                var type = choices[i];
                var card = Bind($"card-{i}", () => Pick(type));
                var level = buffs.GetLevel(type);
                card.Q<Label>("name").text        = NameOf(type);
                card.Q<Label>("description").text = GameText.Get($"Buff{type}Desc");
                card.Q<Label>("levels").text      = $"{LevelText(level)} -> {LevelText(level + 1)}";
                if (i == 0) Focus(card);
            }
            Bind("skip", () => onContinue(health));

            Root.Q<Label>("health").text = $"{GameText.Get("Health")}  {health} / {buffs.MaxHealth}";
            for (var i = 0; i < PlayerBuffs.All.Length; i++)
                Root.Q($"stats-{i / StatsPerColumn}").Add(StatRow(PlayerBuffs.All[i]));
        }

        private void Pick(BuffType type)
        {
            var oldMaxHealth = _buffs.MaxHealth;
            _buffs.Apply(type);
            _onContinue(type == BuffType.MaxHealth
                ? (int)Math.Round(_health * (double)_buffs.MaxHealth / oldMaxHealth)
                : _health);
        }

        private VisualElement StatRow(BuffType type)
        {
            var row = new VisualElement();
            row.AddToClassList("stat-row");
            row.Add(Cell(NameOf(type), "stat-name"));
            row.Add(Cell(_buffs.StatValue(type), "stat-value"));
            row.Add(Cell(LevelText(_buffs.GetLevel(type)), "stat-level"));
            return row;
        }

        private static Label Cell(string text, string className)
        {
            var label = new Label(text);
            label.AddToClassList(className);
            return label;
        }

        private static string NameOf(BuffType type) => GameText.Get($"Buff{type}");

        private static string LevelText(int level) => $"{GameText.Get("Level")} {level}";
    }
}
