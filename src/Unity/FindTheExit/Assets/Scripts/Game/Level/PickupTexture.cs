using UnityEngine;

namespace FindTheExit.Game.Level
{
    // A 16x16 first-aid box: grey with a dark border and a red cross.
    public static class PickupTexture
    {
        private const int Size = 16;
        private const int BoxMin = 2;
        private const int BoxMax = 13;
        private const int CrossMin = 6;
        private const int CrossMax = 9;

        private static readonly Color32 Clear = new(0, 0, 0, 0);
        private static readonly Color32 Cross = new(220, 40, 40, 255);
        private static readonly Color32 Border = new(50, 50, 50, 255);
        private static readonly Color32 Box = new(200, 200, 195, 255);

        public static Texture2D Create()
        {
            var pixels = new Color32[Size * Size];
            for (var y = 0; y < Size; y++)
            for (var x = 0; x < Size; x++)
                pixels[y * Size + x] = PixelAt(x, y);

            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                name = "Health pickup",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static Color32 PixelAt(int x, int y)
        {
            if (x < BoxMin || x > BoxMax || y < BoxMin || y > BoxMax) return Clear;
            if ((x >= CrossMin && x <= CrossMax) || (y >= CrossMin && y <= CrossMax)) return Cross;
            return x == BoxMin || x == BoxMax || y == BoxMin || y == BoxMax ? Border : Box;
        }
    }
}
