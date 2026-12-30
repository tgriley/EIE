using FindTheExit.Core.World;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FindTheExit.Game.Level
{
    // Turns a Map into one mesh with a submesh per surface. Only faces that can
    // be seen from a walkable tile are built.
    public static class LevelMeshBuilder
    {
        public const int WallSubmesh = 0;
        public const int DoorSubmesh = 1;
        public const int FloorSubmesh = 2;
        public const int CeilingSubmesh = 3;
        private const int SubmeshCount = 4;

        private static readonly (int X, int Y)[] Neighbours =
        {
            (1, 0),
            (-1, 0),
            (0, 1),
            (0, -1)
        };

        public static Mesh Build(IMap map)
        {
            var geometry = new Geometry();
            for (var y = 0; y < map.Height; y++)
            for (var x = 0; x < map.Width; x++)
            {
                if (map.IsWall(x, y)) continue;
                AddFloorAndCeiling(geometry, x, y);
                foreach (var (dx, dy) in Neighbours)
                {
                    var tile = map.GetTile(x + dx, y + dy);
                    if (tile == Tile.Empty) continue;
                    AddWall(geometry, x, y, dx, dy, tile == Tile.Exit ? DoorSubmesh : WallSubmesh);
                }
            }
            return geometry.ToMesh();
        }

        private static void AddFloorAndCeiling(Geometry geometry, int x, int y)
        {
            var nw = GridSpace.ToWorld(x, y);
            var ne = GridSpace.ToWorld(x + 1, y);
            var se = GridSpace.ToWorld(x + 1, y + 1);
            var sw = GridSpace.ToWorld(x, y + 1);
            var up = Vector3.up * GridSpace.WallHeight;

            geometry.AddQuad(FloorSubmesh, Vector3.up,
                (sw, new Vector2(0, 0)), (nw, new Vector2(0, 1)), (ne, new Vector2(1, 1)), (se, new Vector2(1, 0)));
            geometry.AddQuad(CeilingSubmesh, Vector3.down,
                (nw + up, new Vector2(0, 1)), (sw + up, new Vector2(0, 0)), (se + up, new Vector2(1, 0)), (ne + up, new Vector2(1, 1)));
        }

        // The face between tile (x, y) and its neighbour, seen from (x, y).
        // Textures run right to left, as they do in the original game.
        private static void AddWall(Geometry geometry, int x, int y, int dx, int dy, int submesh)
        {
            var forward = GridSpace.ToDirection(dx, dy);
            var right = Vector3.Cross(Vector3.up, forward);
            var centre = GridSpace.ToWorld(x + 0.5, y + 0.5) + forward * 0.5f;
            var left = centre - right * 0.5f;
            var far = centre + right * 0.5f;
            var up = Vector3.up * GridSpace.WallHeight;

            geometry.AddQuad(submesh, -forward,
                (left, new Vector2(1, 0)), (left + up, new Vector2(1, 1)), (far + up, new Vector2(0, 1)), (far, new Vector2(0, 0)));
        }

        private sealed class Geometry
        {
            private readonly List<Vector3> _vertices = new();
            private readonly List<Vector3> _normals = new();
            private readonly List<Vector2> _uvs = new();
            private readonly List<int>[] _triangles = new List<int>[SubmeshCount];

            public Geometry()
            {
                for (var i = 0; i < SubmeshCount; i++) _triangles[i] = new List<int>();
            }

            // Corners go clockwise as seen from the side the quad faces.
            public void AddQuad(int submesh, Vector3 normal, params (Vector3 Position, Vector2 Uv)[] corners)
            {
                var first = _vertices.Count;
                foreach (var (position, uv) in corners)
                {
                    _vertices.Add(position);
                    _normals.Add(normal);
                    _uvs.Add(uv);
                }
                _triangles[submesh].AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }

            public Mesh ToMesh()
            {
                var mesh = new Mesh { name = "Level", indexFormat = IndexFormat.UInt32, subMeshCount = SubmeshCount };
                mesh.SetVertices(_vertices);
                mesh.SetNormals(_normals);
                mesh.SetUVs(0, _uvs);
                for (var i = 0; i < SubmeshCount; i++) mesh.SetTriangles(_triangles[i], i);
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
