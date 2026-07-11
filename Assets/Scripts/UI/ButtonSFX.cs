using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Ethereon.Core;

namespace Ethereon.UI
{
    [RequireComponent(typeof(Button))]
    public class ButtonSFX : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler
    {
        [SerializeField] private AudioClip hoverClipOverride;
        [SerializeField] private AudioClip pressClipOverride;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button == null || !button.interactable) return;
            AudioManager.Instance?.PlayUIHover(hoverClipOverride);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (button == null || !button.interactable) return;
            AudioManager.Instance?.PlayUI(pressClipOverride);
        }
    }
}
