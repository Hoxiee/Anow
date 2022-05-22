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

        protected override void RenderFrame(Sprite frame, Vector2 offset)
        {
            _image.sprite = frame;
            _image.transform.localPosition = new Vector3(_position.x + offset.x, _position.y + offset.y);
        }

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("DEBUG")]
        [Button("Start animation", ButtonStyle.FoldoutButton, Expanded = true), DisableInEditorMode]
        private void DebugStartAnimation(string animationName, bool startRepeated)
        {
            Debug.Log($"[DEBUG] Starting \"{animationName}\" animation");
            _image ??= GetComponent<Image>();
            StartAnimation(animationName, startRepeated);
        }

        [FoldoutGroup("DEBUG")]
        [Button("Stop animation"), DisableInEditorMode]
        private void DebugStopAnimation()
        {
            Debug.Log($"[DEBUG] Stopping current animation");
            ResetAnimation();
            CancelInvoke();
        }

        [FoldoutGroup("DEBUG")]
        [Button("Continue animation"), DisableInEditorMode]
        private void DebugContinueAnimation()
        {
            Debug.Log($"[DEBUG] Current animation continued");
            ContinueAnimation();
        }

        [FoldoutGroup("DEBUG")]
        [Button("Pause animation"), DisableInEditorMode]
        private void DebugPauseAnimation()
        {
            Debug.Log($"[DEBUG] Current animation paused");
            PauseAnimation();
        }
#endif
    }
}