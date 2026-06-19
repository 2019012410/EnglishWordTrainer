using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Main menu scene (S0Main). Displays navigation buttons for all modes.
    /// </summary>
    public class MainScript : MonoBehaviour
    {
        public DataScript data;
        public HeaderScript header;

        [Header("Navigation Buttons")]
        public Button learnButton;
        public Button controlButton;
        public Button resultsButton;
        public Button settingsButton;
        public Button helpButton;

        private void Awake()
        {
            ResolveReferences();
        }

        private void Start()
        {
            ResolveReferences();

            if (header != null)
            {
                header.Configure(
                    title: "English Words",
                    leftAction: null,
                    rightAction: () => header.OnClickHandler(-1),
                    leftLabel: "",
                    rightLabel: "x"
                );
            }

            if (learnButton != null)
                learnButton.onClick.AddListener(() => LoadScene(1));

            if (controlButton != null)
                controlButton.onClick.AddListener(() => LoadScene(2));

            if (resultsButton != null)
                resultsButton.onClick.AddListener(() => LoadScene(5));

            if (settingsButton != null)
                settingsButton.onClick.AddListener(() => LoadScene(4));

            if (helpButton != null)
                helpButton.onClick.AddListener(() => LoadScene(7));
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1)) LoadScene(7);
            if (Input.GetKeyDown(KeyCode.F2)) LoadScene(4);
            if (Input.GetKeyDown(KeyCode.F5)) LoadScene(1);
            if (Input.GetKeyDown(KeyCode.F6)) LoadScene(2);
            if (Input.GetKeyDown(KeyCode.F7)) LoadScene(5);
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (header != null)
                    header.OnClickHandler(-1);
                else
                    Application.Quit();
            }
        }

        private void ResolveReferences()
        {
            if (header == null)
                header = FindObjectOfType<HeaderScript>();

            if (learnButton == null)
                learnButton = GameObject.Find("BtnLearn")?.GetComponent<Button>();
            if (controlButton == null)
                controlButton = GameObject.Find("BtnControl")?.GetComponent<Button>();
            if (resultsButton == null)
                resultsButton = GameObject.Find("BtnResults")?.GetComponent<Button>();
            if (settingsButton == null)
                settingsButton = GameObject.Find("BtnSettings")?.GetComponent<Button>();
            if (helpButton == null)
                helpButton = GameObject.Find("BtnHelp")?.GetComponent<Button>();
        }

        private void LoadScene(int buildIndex)
        {
            if (header != null)
                header.LoadScene(buildIndex);
            else
                SceneManager.LoadScene(buildIndex);
        }
    }
}
