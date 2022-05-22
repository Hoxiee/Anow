using DG.Tweening;
using UnityEngine;

namespace Game.Scripts.Components.General
{
    [AddComponentMenu("Kato/Game/Shadow Trail", 36)]
    public class ShadowTrail : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private bool emitting;
        [SerializeField] private bool smoothAttenuation;
        
        [Header("Config")]
        [SerializeField] private Color color = new Color32(128, 128, 128, 128);
        [SerializeField] private float distanceBetweenShadows = 0.2f;
        [SerializeField] private float destroyTime = 0.175f;
        
        [Header("Components")]
        [SerializeField] private GameObject shadowPrefab;
        [SerializeField] private SpriteRenderer spriteRenderer;

        private Vector2 _latestPosition = Vector2.zero;

        private void LateUpdate()
        {
            SpawnShadowIfNeeded();
        }

        private void SpawnShadowIfNeeded()
        {
            if (emitting == false) return;

            if (Vector2.Distance(_latestPosition, transform.position) < distanceBetweenShadows) return;

            _latestPosition = transform.position;

            SpawnShadow();
        }

        private void SpawnShadow()
        {
            var shadow = Instantiate(shadowPrefab, transform.position, transform.rotation);

            var shadowRenderer = shadow.GetComponent<SpriteRenderer>();
            shadow.transform.localScale = transform.localScale;
            shadow.transform.position = spriteRenderer.transform.position * shadow.transform.localScale.x;
            shadowRenderer.sprite = spriteRenderer.sprite;
            shadowRenderer.size = spriteRenderer.size;
            shadowRenderer.color = color;

            if (smoothAttenuation == false)
            {
                Destroy(shadow, destroyTime);
            }
            else
            {
                var tween = shadowRenderer.DOFade(0f, destroyTime);
                
                tween.onComplete += () => Destroy(shadow);
            }
        }
    }
}