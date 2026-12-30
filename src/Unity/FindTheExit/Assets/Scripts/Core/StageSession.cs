#nullable enable
using FindTheExit.Core.Entities;
using FindTheExit.Core.World;
using System;
using System.Collections.Generic;

namespace FindTheExit.Core
{
    public enum StageOutcome
    {
        Playing,
        Escaped,
        Died
    }

    // One stage being played: the rules, with no knowledge of Unity.
    public sealed class StageSession
    {
        private const float CameraRaiseTime = 0.4f;
        private const float WeaponBobSpeed = 7f;

        private readonly List<Enemy> _enemies = new();

        public int Stage { get; }
        public Map Map { get; }
        public Player Player { get; }
        public PlayerBuffs Buffs { get; }
        public IReadOnlyList<Enemy> Enemies => _enemies;
        public HealthPickup Pickup { get; }
        public CameraFlash Flash { get; }
        public FogOfWar Fog { get; }
        public StageOutcome Outcome { get; private set; }
        public float Elapsed { get; private set; }
        public float BobPhase { get; private set; }

        public event Action? PickupCollected;
        public event Action? FlashFired;
        public event Action? Escaped;

        public StageSession(int stage, Map map, int startHealth, PlayerBuffs buffs)
        {
            Stage  = stage;
            Map    = map;
            Buffs  = buffs;
            Player = new Player(map.StartX, map.StartY, map.StartAngle, startHealth, buffs);
            Pickup = new HealthPickup(map.PickupSpawn.x, map.PickupSpawn.y);
            Flash  = new CameraFlash(buffs.CameraCooldown, CameraRaiseTime);
            Fog    = new FogOfWar(map.Width, map.Height, buffs.MinimapReveal);

            foreach (var (x, y, type) in map.EnemySpawns)
                if (map.IsValidSpawn(x, y)) _enemies.Add(new Enemy(x, y, type, buffs.StunDuration));
        }

        public void Update(float dt, PlayerInput input, bool raiseHeld, bool shootPressed)
        {
            if (Outcome != StageOutcome.Playing)
            {
                UpdateAfterEnd(dt);
                return;
            }

            Elapsed += dt;
            Fog.Update(Player.PosX, Player.PosY, Map);

            input.CameraRaising = Flash.IsRaised;
            Player.Update(dt, Map, input, _enemies);
            BobPhase += dt * WeaponBobSpeed * Player.MovementRatio;

            Flash.Update(dt, raiseHeld, shootPressed);
            if (Flash.JustFired) FlashFired?.Invoke();

            if (Pickup.TryCollect(Player)) PickupCollected?.Invoke();
            foreach (var enemy in _enemies)
                enemy.Update(dt, Player, Map, _enemies, Flash.IsReady, Flash.JustFired);

            if (Player.ReachedExit)
            {
                Outcome = StageOutcome.Escaped;
                Escaped?.Invoke();
            }
            else if (Player.IsDead)
            {
                Outcome = StageOutcome.Died;
            }
        }

        private void UpdateAfterEnd(float dt)
        {
            if (Outcome == StageOutcome.Died) Player.UpdateDeathSpin(dt);
            Flash.Update(dt, false, false);
        }
    }
}
