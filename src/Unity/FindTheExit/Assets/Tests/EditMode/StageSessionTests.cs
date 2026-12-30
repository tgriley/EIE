using FindTheExit.Core;
using FindTheExit.Core.Entities;
using FindTheExit.Core.World;
using NUnit.Framework;
using System;

namespace FindTheExit.Tests
{
    public class StageSessionTests
    {
        private const float Dt = 1f / 60f;
        private const int SensitiveType = 0;
        private const int ImmuneType = 5;

        [Test]
        public void FlashStunsSensitiveEnemy()
        {
            var session = Corridor(SensitiveType, enemyX: 5);
            var enemy = session.Enemies[0];

            RaiseAndShoot(session);

            Assert.AreEqual(EnemyState.Dazed, enemy.State);
            Assert.That(session.Flash.Cooldown, Is.GreaterThan(4.5f));
        }

        [Test]
        public void RaisedCameraMakesSensitiveEnemyFlee()
        {
            var session = Corridor(SensitiveType, enemyX: 5);
            Run(session, 0.6f, raise: true);
            Assert.AreEqual(EnemyState.Flee, session.Enemies[0].State);
        }

        [Test]
        public void ImmuneEnemyIgnoresFlash()
        {
            var session = Corridor(ImmuneType, enemyX: 5);
            RaiseAndShoot(session);
            Assert.AreEqual(EnemyState.Chase, session.Enemies[0].State);
        }

        [Test]
        public void EnemyKillsPlayerWhoStandsStill()
        {
            var session = Corridor(ImmuneType, enemyX: 4);
            Run(session, 30f);
            Assert.AreEqual(StageOutcome.Died, session.Outcome);
            Assert.AreEqual(0, session.Player.Health);
        }

        [Test]
        public void WalkingIntoExitWins()
        {
            var session = Corridor(null, 0);
            var escaped = 0;
            session.Escaped += () => escaped++;
            Run(session, 5f, new PlayerInput { MoveForward = true });
            Assert.AreEqual(StageOutcome.Escaped, session.Outcome);
            Assert.AreEqual(1, escaped);
        }

        [Test]
        public void SprintingDrainsStaminaUntilItRecovers()
        {
            var session = Corridor(null, 0);
            Run(session, 1.05f, new PlayerInput { MoveBack = true, Running = true });
            Assert.That(session.Player.SprintStamina, Is.LessThan(0.05f));
            Run(session, 8f);
            Assert.AreEqual(session.Player.SprintMax, session.Player.SprintStamina);
        }

        // One row, start at the left facing the exit at the right.
        private static StageSession Corridor(int? enemyType, int enemyX)
        {
            const int width = 12;
            var tiles = new int[3, width];
            for (var y = 0; y < 3; y++)
            for (var x = 0; x < width; x++)
                tiles[y, x] = y == 1 && x > 0 && x < width - 1 ? Tile.Empty : Tile.Wall1;
            tiles[1, width - 1] = Tile.Exit;

            // Leave only the end of the corridor open to the exit.
            for (var x = 1; x < width - 2; x++) tiles[2, x] = Tile.Wall1;

            var spawns = enemyType is { } type
                ? new[] { (enemyX, 1, type) }
                : Array.Empty<(int, int, int)>();
            var map = new Map(tiles, 1.5f, 1.5f, 0f, spawns, 0, new FixedRandom());
            return new StageSession(0, map, 100, new PlayerBuffs());
        }

        private static void RaiseAndShoot(StageSession session)
        {
            Run(session, 0.6f, raise: true);
            session.Update(Dt, default, true, true);
        }

        private static void Run(StageSession session, float seconds, PlayerInput input = default, bool raise = false)
        {
            for (var t = 0f; t < seconds; t += Dt) session.Update(Dt, input, raise, false);
        }

        // Always picks the last candidate, which puts the exit at the corridor's end.
        private sealed class FixedRandom : Random
        {
            public override int Next(int maxValue) => maxValue - 1;
        }
    }
}
