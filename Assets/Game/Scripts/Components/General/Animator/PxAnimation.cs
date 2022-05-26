using System.Collections.Generic;
using UnityEngine;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Game.Scripts.Components.General.Animator
{
    [CreateAssetMenu(menuName = "Kato/Animator/Px Animation", fileName = "Animation", order = 51)]
    public class PxAnimation : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public List<Clip> Clips { get; private set; }

        public PxAnimation(string name, List<Clip> clips)
        {
            Name = name;
            Clips = clips;
        }

        [System.Serializable]
        public struct Clip
        {
            #if ODIN_INSPECTOR
            [field: SerializeField, PreviewField(ObjectFieldAlignment.Right)] public Sprite Sprite { get; private set; }
            [field: SerializeField] public Vector2 Offset { get; private set; }
            #else
            [field: SerializeField] public Sprite Sprite { get; private set; }
            [field: SerializeField] public Vector2 Offset { get; private set; }
            #endif

            public Clip(Sprite sprite, Vector2 offset)
            {
                Sprite = sprite;
                Offset = offset;
            }
        }
    }
}