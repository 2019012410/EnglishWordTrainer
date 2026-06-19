using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Attached to the MainToggle prefab. Used on the Control scene (S2Control)
    /// for topic selection toggles. Tracks selection state for scroll position.
    /// </summary>
    public class MainToggleScript : MonoBehaviour, ISelectHandler
    {
        public DataScript data;

        public void OnSelect(BaseEventData eventData)
        {
            if (data != null)
                data.CurrentTopicIndex = transform.GetSiblingIndex();
        }

        /// <summary>
        /// Initializes the toggle with text, index, and a callback for value changes.
        /// </summary>
        public void Init(string text, int index, System.Action<int, bool> onToggle)
        {
            Text label = GetComponentInChildren<Text>();
            if (label != null)
                label.text = text;

            Toggle toggle = GetComponent<Toggle>();
            if (toggle != null && onToggle != null)
            {
                int capturedIndex = index; // Capture to avoid closure issues
                toggle.onValueChanged.AddListener(b => onToggle(capturedIndex, b));
            }
        }
    }
}
