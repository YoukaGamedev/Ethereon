using UnityEngine;
using UnityEngine.UI;

namespace Ethereon.VisualNovel
{
    public class VNHistoryUI : MonoBehaviour
    {
        [SerializeField] private Transform contentContainer;
        [SerializeField] private Text entryPrefab;

        public void Append(VNLine line)
        {
            if (contentContainer == null || entryPrefab == null) return;
            Text entry = Instantiate(entryPrefab, contentContainer);
            entry.text = $"<b>{line.speakerName}</b>: {line.text}";
        }

        public void Clear()
        {
            for (int i = contentContainer.childCount - 1; i >= 0; i--)
                Destroy(contentContainer.GetChild(i).gameObject);
        }
    }
}
