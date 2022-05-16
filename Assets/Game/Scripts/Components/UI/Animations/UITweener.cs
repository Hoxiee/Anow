using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Components.UI.Animations
{
    [AddComponentMenu("Kato/UI/Animations/UI Tweener", 38)]
    public class UITweener : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private bool skipAnimation;

        [Header("Animations")]
        [SerializeField] private List<UITweenerClip> clips;

        private void Start()
        {
            foreach (var clip in clips)
            {
                clip.UpdateDefaultValues();
            }
        }

        public void SetSkipAnimation(bool skip)
        {
            skipAnimation = skip;
        }

        public void RunAnimation(string animationName)
        {
            clips.Find(anim => anim.Name == animationName)?.RunAnimation(skipAnimation);
        }

        public void RollbackAnimation(string animationName)
        {
            clips.Find(anim => anim.Name == animationName)?.RunAnimation(skipAnimation, true);
        }

        public void RollbackAnimations()
        {
            foreach (var clip in clips)
            {
                clip.RunAnimation(skipAnimation, true);
            }
        }
    }
}