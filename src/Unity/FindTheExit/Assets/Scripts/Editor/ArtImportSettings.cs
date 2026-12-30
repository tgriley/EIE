using UnityEditor;
using UnityEngine;

namespace FindTheExit.Editor
{
    // Pixel art stays pixel-exact: no filtering, mipmaps, resizing or compression.
    public sealed class ArtImportSettings : AssetPostprocessor
    {
        private const string TexturesFolder = "Assets/Art/Textures/";
        private const string SpritesFolder = "Assets/Art/Sprites/";

        private void OnPreprocessTexture()
        {
            var tiles = assetPath.StartsWith(TexturesFolder);
            if (!tiles && !assetPath.StartsWith(SpritesFolder)) return;

            var importer = (TextureImporter)assetImporter;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.wrapMode = tiles ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        }
    }
}
