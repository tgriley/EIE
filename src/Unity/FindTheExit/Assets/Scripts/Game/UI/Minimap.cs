using FindTheExit.Core;
using FindTheExit.Core.World;
using System;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace FindTheExit.Game.UI
{
    // Fog-of-war map: only the tiles, enemies and pickup the player has seen.
    // Painted into a texture with one pixel per canvas unit.
    public sealed class Minimap : IDisposable
    {
        private const int TileSize = 8;
        private const int Border = 2;
        private const int MarkerSize = 4;
        private const int PlayerSize = 5;
        private const int FacingLength = 6;

        private static readonly Color32 Background = new(0, 0, 0, 200);
        private static readonly Color32 Wall = new(160, 150, 140, 255);
        private static readonly Color32 Floor = new(30, 28, 25, 255);
        private static readonly Color32 Exit = new(60, 200, 220, 255);
        private static readonly Color32 PlayerColor = new(60, 200, 60, 255);
        private static readonly Color32 EnemyColor = new(220, 30, 30, 255);
        private static readonly Color32 PickupColor = new(240, 240, 235, 255);

        private readonly StageSession _session;
        private readonly Texture2D _texture;
        private readonly Color32[] _pixels;
        private readonly int _width;
        private readonly int _height;

        public Minimap(VisualElement element, StageSession session)
        {
            _session = session;
            _width   = session.Map.Width * TileSize + Border * 2;
            _height  = session.Map.Height * TileSize + Border * 2;
            _pixels  = new Color32[_width * _height];
            _texture = new Texture2D(_width, _height, TextureFormat.RGBA32, false)
            {
                name = "Minimap",
                filterMode = FilterMode.Point
            };
            element.style.width = _width;
            element.style.height = _height;
            element.style.backgroundImage = _texture;
        }

        public void Redraw()
        {
            Array.Fill(_pixels, Background);

            var map = _session.Map;
            for (var y = 0; y < map.Height; y++)
            for (var x = 0; x < map.Width; x++)
                if (_session.Fog.IsSeen(x, y))
                    Fill(x * TileSize, y * TileSize, TileSize - 1, ColorOf(map.GetTile(x, y)));

            if (!_session.Pickup.IsCollected) DrawMarker(_session.Pickup.PosX, _session.Pickup.PosY, PickupColor);
            foreach (var enemy in _session.Enemies) DrawMarker(enemy.PosX, enemy.PosY, EnemyColor);
            DrawPlayer();

            _texture.SetPixels32(_pixels);
            _texture.Apply(false);
        }

        public void Dispose() => Object.Destroy(_texture);

        private void DrawPlayer()
        {
            var player = _session.Player;
            var x = (int)(player.PosX * TileSize);
            var y = (int)(player.PosY * TileSize);
            Fill(x - PlayerSize / 2, y - PlayerSize / 2, PlayerSize, PlayerColor);
            for (var i = 0; i <= FacingLength; i++)
                Fill(x + (int)Math.Round(player.DirX * i), y + (int)Math.Round(player.DirY * i), 1, PlayerColor);
        }

        private void DrawMarker(double x, double y, Color32 color)
        {
            if (!_session.Fog.IsSeen((int)x, (int)y)) return;
            Fill((int)(x * TileSize) - MarkerSize / 2, (int)(y * TileSize) - MarkerSize / 2, MarkerSize, color);
        }

        // Map coordinates start at the top left; texture rows start at the bottom.
        private void Fill(int left, int top, int size, Color32 color)
        {
            for (var y = Math.Max(0, top + Border); y < Math.Min(_height, top + Border + size); y++)
            for (var x = Math.Max(0, left + Border); x < Math.Min(_width, left + Border + size); x++)
                _pixels[(_height - 1 - y) * _width + x] = color;
        }

        private static Color32 ColorOf(int tile) => tile switch
        {
            Tile.Empty => Floor,
            Tile.Exit  => Exit,
            _          => Wall
        };
    }
}
