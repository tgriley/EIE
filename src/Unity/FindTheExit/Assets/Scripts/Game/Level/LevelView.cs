using FindTheExit.Core.Entities;
using FindTheExit.Core.World;
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FindTheExit.Game.Level
{
    // The scene objects for one stage: level mesh, enemy and pickup sprites, and
    // the player's view camera. It only mirrors the game state it is given.
    public sealed class LevelView : IDisposable
    {
        private const float PickupHeight = 0.5f;

        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        private static readonly int FogEnd = Shader.PropertyToID("_FogEnd");

        public RenderTexture Picture => _camera.targetTexture;

        private readonly GameAssets _assets;
        private readonly Camera _camera;
        private readonly GameObject _root;
        private readonly Mesh _levelMesh;
        private readonly Material[] _levelMaterials;
        private readonly Texture2D _pickupTexture;
        private readonly SpriteQuad _pickupSprite;
        private readonly HealthPickup _pickup;
        private readonly List<(Enemy Enemy, SpriteQuad Sprite, StunCountdown Countdown)> _enemies = new();

        public LevelView(GameAssets assets, Camera camera, Map map,
            IReadOnlyList<Enemy> enemies, HealthPickup pickup, double sightRange)
        {
            _assets = assets;
            _camera = camera;
            _pickup = pickup;
            _root = new GameObject("Level");

            var theme = assets.Themes[map.TextureVariant];
            _levelMaterials = new Material[4];
            _levelMaterials[LevelMeshBuilder.WallSubmesh]    = Textured(assets.WallMaterial, theme.Wall);
            _levelMaterials[LevelMeshBuilder.DoorSubmesh]    = Textured(assets.WallMaterial, assets.Door);
            _levelMaterials[LevelMeshBuilder.FloorSubmesh]   = Textured(assets.PlaneMaterial, theme.Floor);
            _levelMaterials[LevelMeshBuilder.CeilingSubmesh] = Textured(assets.PlaneMaterial, theme.Ceiling);
            _levelMesh = LevelMeshBuilder.Build(map);
            _root.AddComponent<MeshFilter>().sharedMesh = _levelMesh;
            _root.AddComponent<MeshRenderer>().sharedMaterials = _levelMaterials;

            foreach (var enemy in enemies)
            {
                var sprite = new SpriteQuad($"Enemy {enemy.Type}", _root.transform, assets.SpriteMaterial, GridSpace.WallHeight);
                _enemies.Add((enemy, sprite, new StunCountdown(sprite.Transform, assets.CountdownMaterial)));
            }

            _pickupTexture = PickupTexture.Create();
            _pickupSprite = new SpriteQuad("Health pickup", _root.transform, assets.SpriteMaterial, PickupHeight);
            _pickupSprite.SetTexture(_pickupTexture);

            Shader.SetGlobalFloat(FogEnd, (float)sightRange);
        }

        public void Sync(ICamera player)
        {
            var facing = Quaternion.LookRotation(GridSpace.ToDirection(player.DirX, player.DirY));
            _camera.transform.SetPositionAndRotation(
                GridSpace.ToWorld(player.PosX, player.PosY, GridSpace.EyeHeight), facing);

            foreach (var (enemy, sprite, countdown) in _enemies)
            {
                sprite.Place(enemy.PosX, enemy.PosY, facing);
                sprite.SetTexture(SheetFor(enemy));
                sprite.SetFrame(enemy.AnimFrame, Enemy.FrameCount);
                countdown.Show(enemy.DazeRemaining);
            }

            _pickupSprite.Place(_pickup.PosX, _pickup.PosY, facing);
            _pickupSprite.Transform.gameObject.SetActive(!_pickup.IsCollected);
        }

        public void Dispose()
        {
            foreach (var (_, sprite, countdown) in _enemies)
            {
                sprite.Release();
                countdown.Release();
            }
            _pickupSprite.Release();
            foreach (var material in _levelMaterials) Object.Destroy(material);
            Object.Destroy(_pickupTexture);
            Object.Destroy(_levelMesh);
            Object.Destroy(_root);
        }

        private Texture2D SheetFor(Enemy enemy) => enemy.IsHiding && !enemy.CameraImmune
            ? _assets.EnemyHideSheets[enemy.Type]
            : _assets.EnemySheets[enemy.Type];

        private static Material Textured(Material template, Texture2D texture)
        {
            var material = new Material(template);
            material.SetTexture(BaseMap, texture);
            return material;
        }
    }
}
