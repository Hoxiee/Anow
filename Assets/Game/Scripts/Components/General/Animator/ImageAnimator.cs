using UnityEngine;
using UnityEngine.UI;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Game.Scripts.Components.General.Animator
{
    [RequireComponent(typeof(Image))]
    [AddComponentMenu("Kato/Game/Animator/Px Image Animator", 36)]
    public class ImageAnimator : PxAnimator
    {
        private Image _image;
        private Vector3 _position;

        protected override void Awake()
        {
            base.Awake();

            _image = GetComponent<Image>();
            _position = _image.transform.localPosition;
        }

        protected override void RenderFrame()
        {
            _image.sprite = CurrentAnimation.Clips[CurrentFrame].Sprite;
            _image.transform.localPosition = new Vector3(
                _position.x + CurrentAnimation.Clips[CurrentFrame].Offset.x,
                _position.y + CurrentAnimation.Clips[CurrentFrame].Offset.y);
            
            Debug.LogWarning($"[IMAGE RENDERER][{CurrentAnimation.Name}] Current: {CurrentFrame}, Next: {NextFrame}");
        }
        
#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("DEBUG")]
        [Button("Start animation", ButtonStyle.FoldoutButton), EnableIf("@UnityEngine.Application.isPlaying")]
        private void DebugStartAnimation(string animationName, bool startRepeated)
        {
            Debug.Log($"[DEBUG] Starting \"{animationName}\" animation");
            _image ??= GetComponent<Image>();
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