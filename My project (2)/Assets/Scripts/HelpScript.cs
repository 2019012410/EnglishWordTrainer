using UnityEngine;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Help scene (SHelp). Loads and displays help content from help.txt resource.
    /// </summary>
    public class HelpScript : MonoBehaviour
    {
        [Header("UI References")]
        public ScrollRect scrollRect;
        public Text contentText;

        private void Start()
        {
            if (contentText == null)
                contentText = GetComponent<Text>() ?? GetComponentInChildren<Text>();
            if (scrollRect == null)
                scrollRect = GetComponentInParent<ScrollRect>();

            if (contentText == null) return;

            // Load help text from Resources
            TextAsset helpAsset = Resources.Load<TextAsset>("help");
            if (helpAsset != null)
            {
                contentText.text = helpAsset.text;
            }
            else
            {
                contentText.text = "Help file not found.\n\n" +
                    "Hotkeys:\n" +
                    "F1 – Help\n" +
                    "F2 – Settings\n" +
                    "F3 – Left header button\n" +
                    "F4 – Right header button\n" +
                    "F5 – Learn\n" +
                    "F6 – Control\n" +
                    "F7 – Results\n" +
                    "Esc – Exit";
            }

            // Scroll to top
            if (scrollRect != null)
                scrollRect.verticalNormalizedPosition = 1f;
        }
    }
}
