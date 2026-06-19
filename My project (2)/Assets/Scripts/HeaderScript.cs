using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Attached to the Header prefab. Handles left/right button actions
    /// and keyboard shortcuts (F3/F4). Scene scripts configure header behavior
    /// by finding and calling Configure() on this component.
    /// </summary>
    public class HeaderScript : MonoBehaviour
    {
        [Header("UI References")]
        public Text titleText;
        public Button leftButton;
        public Text leftButtonLabel;
        public Button rightButton;
        public Text rightButtonLabel;

        private bool configured;

        private void Awake()
        {
            ResolveReferences();
        }

        private void Start()
        {
            if (!configured)
                ConfigureForActiveScene();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F3) && leftButton != null && leftButton.gameObject.activeInHierarchy && leftButton.interactable)
                leftButton.onClick.Invoke();
            if (Input.GetKeyDown(KeyCode.F4) && rightButton != null && rightButton.gameObject.activeInHierarchy && rightButton.interactable)
                rightButton.onClick.Invoke();

            int activeScene = SceneManager.GetActiveScene().buildIndex;
            if (Input.GetKeyDown(KeyCode.Escape) && activeScene != 3)
            {
                OnClickHandler(-1);
                return;
            }

            if (activeScene == 0)
                return;

            if (Input.GetKeyDown(KeyCode.F1)) LoadScene(7);
            if (Input.GetKeyDown(KeyCode.F2)) LoadScene(4);
            if (Input.GetKeyDown(KeyCode.F5)) LoadScene(1);
            if (Input.GetKeyDown(KeyCode.F6)) LoadScene(2);
            if (Input.GetKeyDown(KeyCode.F7)) LoadScene(5);
        }

        private void ResolveReferences()
        {
            if (titleText == null)
                titleText = transform.Find("HText")?.GetComponent<Text>();
            if (leftButton == null)
                leftButton = transform.Find("HLButton")?.GetComponent<Button>();
            if (rightButton == null)
                rightButton = transform.Find("HRButton")?.GetComponent<Button>();
            if (leftButtonLabel == null)
                leftButtonLabel = transform.Find("HLButton/Text")?.GetComponent<Text>();
            if (rightButtonLabel == null)
                rightButtonLabel = transform.Find("HRButton/Text")?.GetComponent<Text>();
        }

        /// <summary>
        /// Scene-based navigation: positive index loads a scene by build index,
        /// -1 quits the application.
        /// </summary>
        public void OnClickHandler(int index)
        {
            if (index >= 0)
                SceneManager.LoadScene(index);
            else if (index == -1)
                QuitApplication();
        }

        /// <summary>
        /// Generic scene navigation by name.
        /// </summary>
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        /// <summary>
        /// Generic scene navigation by build index.
        /// </summary>
        public void LoadScene(int buildIndex)
        {
            SceneManager.LoadScene(buildIndex);
        }

        /// <summary>
        /// Configures the header for a specific scene.
        /// </summary>
        public void Configure(string title, System.Action leftAction, System.Action rightAction,
                              string leftLabel = "", string rightLabel = "")
        {
            ResolveReferences();
            configured = true;

            if (titleText != null)
                titleText.text = title;

            if (leftButton != null)
            {
                leftButton.gameObject.SetActive(leftAction != null || !string.IsNullOrEmpty(leftLabel));
                leftButton.onClick.RemoveAllListeners();
                if (leftAction != null)
                    leftButton.onClick.AddListener(() => leftAction());
            }
            if (leftButtonLabel != null)
                leftButtonLabel.text = leftLabel;

            if (rightButton != null)
            {
                rightButton.gameObject.SetActive(rightAction != null || !string.IsNullOrEmpty(rightLabel));
                rightButton.onClick.RemoveAllListeners();
                if (rightAction != null)
                    rightButton.onClick.AddListener(() => rightAction());
            }
            if (rightButtonLabel != null)
                rightButtonLabel.text = rightLabel;
        }

        private void ConfigureForActiveScene()
        {
            int index = SceneManager.GetActiveScene().buildIndex;
            switch (index)
            {
                case 0: // S0Main
                    Configure("English Words", null, () => OnClickHandler(-1), "", "x");
                    break;
                case 1: // S1Learn
                    Configure("Learn - Topics", () => LoadScene(0), null, "<", "");
                    break;
                case 2: // S2Control
                    Configure("Control - Setup", () => LoadScene(0), null, "<", "");
                    break;
                case 3: // S7Control2
                    Configure("Test", () => LoadScene(2), null, "<", "");
                    break;
                case 4: // S4Settings
                    Configure("Settings", () => LoadScene(0), null, "<", "");
                    break;
                case 5: // S5Results
                    Configure("Results", () => LoadScene(0), null, "<", "");
                    break;
                case 6: // S6Learn2
                    Configure("Words", () => LoadScene(1), null, "<", "");
                    break;
                case 7: // SHelp
                    Configure("Help", () => LoadScene(0), null, "<", "");
                    break;
                default:
                    Configure(SceneManager.GetActiveScene().name, () => LoadScene(0), null, "<", "");
                    break;
            }
        }

        private void QuitApplication()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
