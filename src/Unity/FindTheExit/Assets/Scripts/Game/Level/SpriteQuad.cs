using UnityEngine;

namespace FindTheExit.Game.Level
{
    // A flat sprite standing on the floor that always faces the view plane.
    public sealed class SpriteQuad
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

        private readonly Mesh _mesh;
        private readonly Material _material;

        public Transform Transform { get; }

        public SpriteQuad(string name, Transform parent, Material template, float height)
        {
            var quad = new GameObject(name);
            Transform = quad.transform;
            Transform.SetParent(parent, false);
            Transform.localScale = new Vector3(GridSpace.SpriteWidth, 1f, 1f);

            _mesh = CreateMesh(height);
            _material = new Material(template);
            quad.AddComponent<MeshFilter>().sharedMesh = _mesh;
            quad.AddComponent<MeshRenderer>().sharedMaterial = _material;
        }

        public void SetTexture(Texture2D texture) => _material.SetTexture(BaseMap, texture);

        public void SetFrame(int frame, int frameCount)
        {
            _material.SetTextureScale(BaseMap, new Vector2(1f / frameCount, 1f));
            _material.SetTextureOffset(BaseMap, new Vector2(frame / (float)frameCount, 0f));
        }

        public void Place(double x, double y, Quaternion facing) =>
            Transform.SetPositionAndRotation(GridSpace.ToWorld(x, y), facing);

        public void Release()
        {
            Object.Destroy(_mesh);
            Object.Destroy(_material);
        }

        private static Mesh CreateMesh(float size)
        {
            var half = size / 2f;
            var mesh = new Mesh
            {
                name = "Sprite",
                vertices = new Vector3[] { new(-half, 0f), new(-half, size), new(half, size), new(half, 0f) },
                normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up },
                uv = new Vector2[] { new(0, 0), new(0, 1), new(1, 1), new(1, 0) },
                triangles = new[] { 0, 1, 2, 0, 2, 3 }
            };
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
