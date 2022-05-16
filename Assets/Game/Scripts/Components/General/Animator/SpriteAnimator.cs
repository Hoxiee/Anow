using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Components.General.Animator
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/Game/Sprite Animator", 36)]
    public sealed class SpriteAnimator : MonoBehaviour
    {
        [SerializeField] private Sprite defaultSprite;
        
        private Dictionary<string, PixelAnimation> _animations;
        private SpriteRenderer _spriteRenderer;
        private Image _image;

        internal Action<string> AnimationStarted, AnimationChanged, AnimationStopped;
        internal Action<int> FrameChanged;
        internal Action AnimationFinished;

        internal string CurrentState { get; private set; } = string.Empty;
        internal float AnimationSpeed { get; private set; } = 1f;
        internal bool IsRepeated { get; private set; }
        internal int CurrentFrame { get; private set; }

        internal float AnimationFramerate => _animations[CurrentState].Framerate;
        internal float AnimationDuration => _animations[CurrentState].Frames.Count / AnimationFramerate;
        internal float AnimationLength => _animations[CurrentState].Frames.Count;

        private void OnEnable()
        {
            ContinueAnimation();
        }

        private void OnDisable()
        {
            StopAnimation();
        }

        internal void Init(Dictionary<string, PixelAnimation> animationFrames)
        {
            _animations = animationFrames;

            if (TryGetComponent(out _image) == false)
            {
                _spriteRenderer = GetComponent<SpriteRenderer>();
            }
        }

        internal void ContinueAnimation()
        {
            if (string.IsNullOrEmpty(CurrentState) == false)
            {
                InvokeRepeating(nameof(Animate), 0, 1.0f / AnimationFramerate / AnimationSpeed);
            }
        }

        internal bool StartAnimation(string state, bool repeated = true)
        {
            CurrentFrame = 0;
            IsRepeated = repeated;
            
            StopAnimation();
            if (SetState(state) == false) return false;
            ContinueAnimation();

            AnimationStarted?.Invoke(CurrentState);

            return true;
        }

        internal void StopAnimation()
        {
            CancelInvoke();
            ResetAnimationSpeed();
            
            AnimationStopped?.Invoke(CurrentState);
        }

        internal void SetAnimationSpeed(float speed)
        {
            AnimationSpeed = speed;
            
            CancelInvoke();
            ContinueAnimation();
        }

        private bool SetState(string state)
        {
            CurrentState = string.Empty;
            CurrentFrame = 0;

            if (_animations.ContainsKey(state) == false || _animations[state].Frames.Count < 1)
            {
                if (_image == null && defaultSprite != null)
                {
                    _spriteRenderer.sprite = defaultSprite;
                }
                
                AnimationChanged?.Invoke(CurrentState);
                return false;
            }

            CurrentState = state;
            
            AnimationChanged?.Invoke(CurrentState);

            return true;
        }

        internal void ResetAnimationSpeed()
        {
            AnimationSpeed = 1f;
        }

        private void Animate()
        {
            if (_animations.Count == 0) return;

            if (_image != null)
            {
                _image.sprite = _animations[CurrentState].Frames[CurrentFrame];
            }
            else
            {
                _spriteRenderer.sprite = _animations[CurrentState].Frames[CurrentFrame];
                
                _spriteRenderer.transform.localPosition = _animations[CurrentState].Offset[CurrentFrame];
            }

            FrameChanged?.Invoke(CurrentFrame);
            
            CurrentFrame = CurrentFrame >= _animations[CurrentState].Frames.Count - 1
                ? 0
                : CurrentFrame + 1;

            if (CurrentFrame != 0) return;

            if (IsRepeated == false)
            {
                StopAnimation();
            }

            AnimationFinished?.Invoke();
        }
    }
}