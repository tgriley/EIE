using System.Collections.Generic;
using UnityEngine;

namespace FindTheExit.Game.Level
{
    // Whole seconds of stun left, drawn over an enemy's head in chunky 3x5 digits.
    public sealed class StunCountdown
    {
        private const int GlyphWidth = 3;
        private const int GlyphHeight = 5;
        private const float PixelSize = 1f / 40f;
        private const float ShadowOffset = PixelSize / 2f;
        private const float ShadowDepth = 0.002f;
        private const float HeadGap = 2f * PixelSize;

        private static readonly Color32 Lit = new(255, 230, 80, 255);
        private static readonly Color32 Shadow = new(0, 0, 0, 255);

        private static readonly string[] Glyphs =
        {
            "111101101101111",
            "010110010010111",
            "111001111100111",
            "111001111001111",
            "101101111001001",
            "111100111001111",
            "111100111101111",
            "111001010010010",
            "111101111101111",
            "111101111001111"
        };

        private readonly GameObject _object;
        private readonly Mesh _mesh;
        private int _shown;

        public StunCountdown(Transform parent, Material material)
        {
            _object = new GameObject("Stun countdown");
            _object.transform.SetParent(parent, false);
            _object.transform.localPosition = Vector3.up * (GridSpace.WallHeight + HeadGap);
            _mesh = new Mesh { name = "Stun countdown" };
            _object.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _object.AddComponent<MeshRenderer>().sharedMaterial = material;
            _object.SetActive(false);
        }

        public void Show(float seconds)
        {
            var whole = Mathf.CeilToInt(seconds);
            if (whole == _shown) return;
            _shown = whole;
            _object.SetActive(whole > 0);
            if (whole > 0) Rebuild(whole.ToString());
        }

        public void Release() => Object.Destroy(_mesh);

        private void Rebuild(string text)
        {
            var vertices = new List<Vector3>();
            var colors = new List<Color32>();
            var triangles = new List<int>();
            var columns = text.Length * GlyphWidth + text.Length - 1;

            for (var i = 0; i < text.Length; i++)
            for (var row = 0; row < GlyphHeight; row++)
            for (var column = 0; column < GlyphWidth; column++)
            {
                if (Glyphs[text[i] - '0'][row * GlyphWidth + column] == '0') continue;
                var x = (i * (GlyphWidth + 1) + column - columns / 2f) * PixelSize;
                var y = (GlyphHeight - 1 - row) * PixelSize;
                AddPixel(new Vector3(x + ShadowOffset, y - ShadowOffset, ShadowDepth), Shadow);
                AddPixel(new Vector3(x, y, 0f), Lit);
            }

            _mesh.Clear();
            _mesh.SetVertices(vertices);
            _mesh.SetColors(colors);
            _mesh.SetTriangles(triangles, 0);

            void AddPixel(Vector3 corner, Color32 color)
            {
                var first = vertices.Count;
                vertices.Add(corner);
                vertices.Add(corner + new Vector3(0f, PixelSize));
                vertices.Add(corner + new Vector3(PixelSize, PixelSize));
                vertices.Add(corner + new Vector3(PixelSize, 0f));
                for (var i = 0; i < 4; i++) colors.Add(color);
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
        }
    }
}
