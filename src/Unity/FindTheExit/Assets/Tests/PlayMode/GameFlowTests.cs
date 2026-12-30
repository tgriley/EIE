using FindTheExit.Core;
using FindTheExit.Core.Entities;
using FindTheExit.Game;
using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace FindTheExit.Tests
{
    public class GameFlowTests
    {
        private const int Seed = 12345;

        private GameDirector _director;
        private VisualElement _ui;

        [UnitySetUp]
        public IEnumerator LoadGame()
        {
            yield return SceneManager.LoadSceneAsync("Game");
            yield return null;
            _director = Object.FindAnyObjectByType<GameDirector>();
            _ui = Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        }

        [UnityTest]
        public IEnumerator OpensOnMainMenu()
        {
            yield return null;
            Assert.IsNotNull(_ui.Q<Button>("start"));
            Assert.IsNull(_director.Session);
        }

        [UnityTest]
        public IEnumerator SettingsReturnToMainMenu()
        {
            Press("settings");
            yield return null;
            Assert.IsNotNull(_ui.Q("sound-value"));
            Press("back");
            yield return null;
            Assert.IsNotNull(_ui.Q<Button>("start"));
        }

        [UnityTest]
        public IEnumerator StageRunsWithWorldAndHud()
        {
            _director.StartRun(Seed);
            var session = _director.Session;
            for (var i = 0; i < 10; i++) yield return null;

            Assert.AreEqual(StageOutcome.Playing, session.Outcome);
            Assert.AreEqual(session.Enemies.Count + 1, GameObject.Find("Level").transform.childCount);
            Assert.AreEqual("100", _ui.Q("health-bar").Q<Label>("value").text);
        }

        [UnityTest]
        public IEnumerator PauseMenuLeadsBackToMainMenu()
        {
            _director.StartRun(Seed);
            yield return null;
            _director.SendMessage("OnApplicationFocus", false);
            Assert.AreEqual(DisplayStyle.Flex, _ui.Q("pause").style.display.value);

            Press("pause-menu");
            yield return null;
            Assert.IsNotNull(_ui.Q<Button>("start"));
            Assert.IsNull(GameObject.Find("Level"));
        }

        [UnityTest]
        public IEnumerator PickingBuffAppliesItAndContinues()
        {
            var buffs = new PlayerBuffs();
            var health = 0;
            _director.ShowBuffSelect(80, buffs, next => health = next);
            yield return null;
            Press("card-0");

            var levels = 0;
            foreach (var type in PlayerBuffs.All) levels += buffs.GetLevel(type);
            Assert.AreEqual(1, levels);
            Assert.That(health, Is.GreaterThanOrEqualTo(80));
        }

        private void Press(string buttonName)
        {
            var button = _ui.Q<Button>(buttonName);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }
    }
}
