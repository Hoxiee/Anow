using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Scripts.Core.Utility;
using UnityEngine;

namespace Game.Scripts.Components.General.Animator
{
    [System.Serializable]
    public class PixelAnimation
    {
        public string Name { get; private set; }
        public string Folder { get; private set; }
        public float Framerate { get; private set; }
        public List<Sprite> Frames { get; private set; }
        public List<Vector2> Offset { get; private set; }
        
        private const float DefaultFramerate = 8;

        public PixelAnimation(string name, float framerate = DefaultFramerate)
        {
            Name = name;
            Framerate = framerate;
        }

        public void InitAnimations(List<Sprite> frames)
        {
            if (frames.Count != 0) return;

            Offset ??= new List<Vector2>();
            Frames = frames;
        }

        public void Init(string name, string componentPath)
        {
            Name = name;
            Framerate = Framerate;

            Offset ??= new List<Vector2>();
            Frames ??= new List<Sprite>();

            var path = Path.Combine(componentPath, "Animations");

            path = string.IsNullOrEmpty(Folder) ? path : Path.Combine(path, Folder);

            if (!Directory.Exists(path)) 
                return;

            var regex = new Regex(@"^([a-zA-Z]{2,10}[1-6]?)_([[1-9]|[1-9][\d]).png$");
            var frames = new DirectoryInfo(path).GetFiles("*.png")
                .Where(file => regex.IsMatch(file.Name))
                .Where(file => regex.Match(file.Name).Groups[1].Value == name)
                .OrderBy(file => regex.Match(file.Name).Groups[2].Value)
                .ToList();

            foreach (var sprite in frames.Select(frame => SpriteLoader.TryLoadSprite(frame.FullName)))
            {
                Frames.Add(sprite);
            }

            if (Offset.Count != Frames.Count)
            {
                if (Offset.Count == 0)
                {
                    Offset = Enumerable.Repeat(Vector2.zero, Frames.Count).ToList();
                    return;
                }

                if (Offset.Count > Frames.Count)
                {
                    Offset = Offset.Take(Frames.Count).ToList();
                    return;
                }

                for (var index = Offset.Count; index < Frames.Count; index++)
                {
                    Offset.Add(Offset.Last());
                }
            }
        }
    }
}