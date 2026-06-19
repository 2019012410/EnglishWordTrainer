using UnityEngine;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Settings scene (S4Settings). Manages application options:
    /// - OptAudioEnRu: auto-play audio in En→Ru tests
    /// - OptTopicsDisplayMode: topic name display variant
    /// - OptFontSize: dynamic font size for lists
    /// </summary>
    public class SettingsScript : MonoBehaviour
    {
        public DataScript data;

        [Header("UI References")]
        public Toggle audioEnRuToggle;
        public Dropdown topicsDisplayDropdown;
        public Slider fontSizeSlider;
        public Text fontSizeValue;

        private void Start()
        {
            ResolveReferences();
            if (data == null)
                return;

            // Initialize UI to reflect current data values

            if (audioEnRuToggle != null)
            {
                audioEnRuToggle.isOn = data.OptAudioEnRu;
                audioEnRuToggle.onValueChanged.AddListener(v => data.OptAudioEnRu = v);
            }

            if (topicsDisplayDropdown != null)
            {
                topicsDisplayDropdown.value = data.OptTopicsDisplayMode;
                topicsDisplayDropdown.onValueChanged.AddListener(v => data.OptTopicsDisplayMode = v);
            }

            if (fontSizeSlider != null)
            {
                fontSizeSlider.minValue = 7;
                fontSizeSlider.maxValue = 14;
                fontSizeSlider.value = data.OptFontSize;
                fontSizeSlider.onValueChanged.AddListener(v =>
                {
                    data.OptFontSize = (int)v;
                    if (fontSizeValue != null)
                        fontSizeValue.text = $"Font Size: {(int)v}";
                });
            }

            if (fontSizeValue != null)
                fontSizeValue.text = $"Font Size: {data.OptFontSize}";
        }

        private void ResolveReferences()
        {
            if (data == null)
                data = Resources.Load<DataScript>("GameData");
            if (audioEnRuToggle == null)
                audioEnRuToggle = GameObject.Find("AudioEnRuToggle")?.GetComponent<Toggle>();
            if (topicsDisplayDropdown == null)
                topicsDisplayDropdown = GameObject.Find("TopicsDisplayDropdown")?.GetComponent<Dropdown>();
            if (fontSizeSlider == null)
                fontSizeSlider = GameObject.Find("FontSizeSlider")?.GetComponent<Slider>();
            if (fontSizeValue == null)
                fontSizeValue = GameObject.Find("FontSizeValue")?.GetComponent<Text>();
        }
    }
}
