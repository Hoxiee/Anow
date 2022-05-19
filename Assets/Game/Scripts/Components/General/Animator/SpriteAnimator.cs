using UnityEngine;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Game.Scripts.Components.General.Animator
{
    [RequireComponent(typeof(SpriteRenderer))]
    [AddComponentMenu("Kato/Game/Animator/Px Sprite Animator", 36)]
    public class SpriteAnimator : PxAnimator
    {
        private SpriteRenderer _spriteRenderer;
        private Vector3 _position;

        protected override void Awake()
        {
            base.Awake();
            
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _position = _spriteRenderer.transform.localPosition;
        }

        protected override void RenderFrame()
        {
            _spriteRenderer.sprite = CurrentAnimation.Clips[CurrentFrame].Sprite;
            _spriteRenderer.transform.localPosition = new Vector3(
                _position.x + CurrentAnimation.Clips[CurrentFrame].Offset.x,
                _position.y + CurrentAnimation.Clips[CurrentFrame].Offset.y);
            
            Debug.LogWarning($"[SPRITE RENDERER][{CurrentAnimation.Name}] Current: {CurrentFrame}, Next: {NextFrame}");
        }

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("DEBUG")]
        [Button("Start animation", ButtonStyle.FoldoutButton), EnableIf("@UnityEngine.Application.isPlaying")]
        private void DebugStartAnimation(string animationName, bool startRepeated)
        {
            Debug.Log($"[DEBUG] Starting \"{animationName}\" animation");
            _spriteRenderer ??= GetComponent<SpriteRenderer>();
            StartAnimation(animationName, startRepeated);
        }

        [FoldoutGroup("DEBUG")]
        [Button("Stop animation"), EnableIf("@UnityEngine.Application.isPlaying")]
        private void DebugStopAnimation()
        {
            Debug.Log($"[DEBUG] Stopping current animation");
            ResetAnimation();
            CancelInvoke();
        }

        [FoldoutGroup("DEBUG")]
        [Button("Continue animation"), EnableIf("@UnityEngine.Application.isPlaying")]
        private void DebugContinueAnimation()
        {
            Debug.Log($"[DEBUG] Current animation continued");
            ContinueAnimation();
        }

        [FoldoutGroup("DEBUG")]
        [Button("Pause animation"), EnableIf("@UnityEngine.Application.isPlaying")]
        private void DebugPauseAnimation()
        {
            Debug.Log($"[DEBUG] Current animation paused");
            PauseAnimation();
        }
#endif
    }
}