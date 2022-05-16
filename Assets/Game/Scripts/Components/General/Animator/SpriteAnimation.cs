using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Components.General.Animator
{
    [System.Serializable]
    public struct SpriteAnimation
    {
        public string Name { get; private set; }
        public int Framerate { get; private set; }
        public List<Sprite> Frames { get; private set; }
        public List<Vector2> Offset { get; private set; }

        private const int DefaultFramerate = 8;

        public SpriteAnimation(string name, int framerate)
        {
            Name = name;
            Framerate = framerate;
            Frames = new List<Sprite>();
            Offset = new List<Vector2>();
        }

        private void AddFrames(List<Sprite> sprites)
        {
            Frames = sprites;
        }
    }
}