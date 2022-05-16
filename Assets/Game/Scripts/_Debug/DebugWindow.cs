using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Scripts._Debug
{
    [RequireComponent(typeof(RectTransform), typeof(DefaultConsoleDrag))]
    public class DebugWindow : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private string windowId;
        [SerializeField] private bool singleInstance;

        public string ID => windowId;
        public bool SingleInstance => singleInstance;

        public void OnPointerClick(PointerEventData eventData)
        {
            Focus();
        }

        public void Focus()
        {
            transform.SetAsLastSibling();
        }

        public void Close()
        {
            Destroy(gameObject);
        }
    }
}