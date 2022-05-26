using System.IO;
using UnityEngine;

namespace Game.Scripts.Core.Utility
{
    public static class SpriteLoader
    {
        public static Sprite TryLoadSprite(string path, FilterMode filterMode = FilterMode.Point)
        {
            if (string.IsNullOrEmpty(path)) return null;
            
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);

            if (!File.Exists(path) || !texture.LoadImage(File.ReadAllBytes(path))) return null;

            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), 
                new Vector2(0.5f, 0.5f), 100.0f);
            sprite.texture.filterMode = filterMode;

            return sprite;
        }

        public static Sprite TryLoadSprite(byte[] bytes, FilterMode filterMode = FilterMode.Point)
        {
            if (bytes.Length == 0) return null;

            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);

            if (!texture.LoadImage(bytes)) return null;

            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), 
                new Vector2(0.5f, 0.5f), 100.0f);
            sprite.texture.filterMode = filterMode;

            return sprite;
        }

        public static Texture2D TryLoadTexture2D(string path, FilterMode filterMode = FilterMode.Point)
        {
            if (string.IsNullOrEmpty(path)) return null;
            
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);

            if (!File.Exists(path) || !texture.LoadImage(File.ReadAllBytes(path))) return null;

            texture.filterMode = filterMode;

            return texture;
        }
    }
}