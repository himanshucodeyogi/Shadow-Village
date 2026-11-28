using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Editor.Builders
{
    /// <summary>Renders a shading function into a PNG under Art/Placeholder and imports it as a sprite.</summary>
    internal static class SpriteFactory
    {
        public const string ArtFolder = "Assets/_Project/Art/Placeholder";

        /// <param name="shade">Called per pixel with the pixel centre in pixel coordinates (origin bottom-left).</param>
        /// <param name="border">9-slice border in pixels (left, bottom, right, top), for UI panels.</param>
        public static Sprite Create(string name, int width, int height, float pixelsPerUnit, Vector2 pivot,
            Func<Vector2, Color> shade, Vector4 border = default)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = shade(new Vector2(x + 0.5f, y + 0.5f));
            texture.SetPixels(pixels);
            texture.Apply();

            string path = $"{ArtFolder}/{name}.png";
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteBorder = border;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();

            return Load(name);
        }

        public static Sprite Load(string name)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtFolder}/{name}.png");
            if (sprite == null)
                throw new InvalidOperationException($"Missing placeholder sprite {name}.png");
            return sprite;
        }
    }
}
