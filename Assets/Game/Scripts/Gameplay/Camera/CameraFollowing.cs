using DG.Tweening;
using UnityEngine;

namespace Game.Scripts.Gameplay.Camera
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UnityEngine.Camera))]
    public class CameraFollowing : MonoBehaviour
    {
        [SerializeField] private bool isFollow = true;

        [Header("General")]
        [SerializeField] private Transform target;

        [Header("Config")]
        [SerializeField] private float followSmoothTime = 0.5f;
        [SerializeField] private float zoomSmoothTime = 0.5f;
        [SerializeField] private Vector3 offset = new(0, 0, -10);
        [SerializeField] private float zoom = 5;

        internal UnityEngine.Camera Camera { get; private set; }

        internal bool IsFollow
        {
            get => isFollow;
            set => isFollow = value;
        }

        internal Transform Target
        {
            get => target;
            set => target = value;
        }

        internal float Zoom
        {
            get => zoom;
            set
            {
                if (value is > 1 or < 50)
                {
                    Camera.DOOrthoSize(value, zoomSmoothTime);
                }
            }
        }

        private Vector3 _velocity;

        private void Awake()
        {
            Camera = GetComponent<UnityEngine.Camera>();
        }

        private void Start()
        {
            Camera.orthographicSize = zoom;
        }

        private void LateUpdate()
        {
            if (isFollow && target)
            {
                Follow();
            }
        }

        internal void ManualFollow()
        {
            Follow();
        }

        private void Follow()
        {
            transform.position = 
                Vector3.SmoothDamp(transform.position, target.position + offset, ref _velocity, followSmoothTime);
        }

#if UNITY_EDITOR
        #region EDITOR
        [ContextMenu("Update Camera Values")]
        private void Editor_UpdateCameraValues()
        {
            UnityEditor.Undo.RecordObject(gameObject, "Updated Camera Values");
            
            Camera.orthographicSize = zoom;
            transform.position = target.position + offset;
        }
        #endregion
#endif
    }
}
