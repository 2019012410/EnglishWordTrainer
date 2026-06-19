using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Control — Test Execution scene (S7Control2).
    /// Displays questions with 5 answer choices, progress bar, and live rating.
    /// Handles the full test flow: question → answer → correction → next question.
    /// </summary>
    public class Control2Script : MonoBehaviour
    {
        public DataScript data;

        private EventSystem es;
        private Text headerText;
        private Image progressBar;
        private string title;
        private float progress;
        private string[] labels = new string[6];
        private Button[] buttons = new Button[6];
        private Text[] texts = new Text[6];

        private void Start()
        {
            if (data == null)
                data = Resources.Load<DataScript>("GameData");
            if (data == null)
                return;

            // Cache UI references
            es = GameObject.Find("EventSystem")?.GetComponent<EventSystem>();
            headerText = GameObject.Find("HText")?.GetComponent<Text>();
            progressBar = GameObject.Find("ProgressBar")?.GetComponent<Image>();

            // Find the 6 buttons (question + 5 answers)
            for (int i = 0; i < 6 && i < transform.childCount; i++)
            {
                buttons[i] = transform.GetChild(i).GetComponent<Button>();
                texts[i] = transform.GetChild(i).GetComponentInChildren<Text>();
            }

            // Ensure Main Camera has AudioSource
            if (Camera.main != null && Camera.main.GetComponent<AudioSource>() == null)
                Camera.main.gameObject.AddComponent<AudioSource>();

            // Wiring up answer buttons with closure-safe lambdas
            for (int i = 0; i < 6; i++)
            {
                if (buttons[i] != null)
                {
                    int buttonIndex = i;
                    buttons[i].onClick.AddListener(() => OnButtonClicked(buttonIndex));
                }
            }

            // Start or resume the test prepared by S2Control.
            if (!data.HasActiveTest)
                data.InitTest();
            NextQuestion();
        }

        /// <summary>
        /// Advances to the next question. If test is complete, navigates to results.
        /// </summary>
        private void NextQuestion()
        {
            bool hasMore = data.NextQuestion(labels, out title, out progress);

            if (!hasMore)
            {
                UpdateTestInfo();
                if (data.IsTestComplete)
                {
                    data.SaveResult();
                    Invoke(nameof(GoToResults), 2f);
                }
                else
                {
                    Invoke(nameof(GoToControl), 2f);
                }
                return;
            }

            UpdateTestInfo();
            UpdateQuestionUI();
        }

        /// <summary>
        /// Handles a button click (0 = question/play audio, 1-5 = answer choices).
        /// </summary>
        private void OnButtonClicked(int index)
        {
            if (buttons[index] == null || !buttons[index].interactable)
                return;

            if (index == 0)
            {
                // Question button: replay audio
                data.AdditionalTestAction();
                return;
            }

            // Answer button (1-5)
            string result = data.CheckAnswer(index, ref title, ref progress);

            if (string.IsNullOrEmpty(result))
            {
                // Correct answer
                NextQuestion();
            }
            else
            {
                // Wrong answer: update UI with correction info
                UpdateTestInfo();
                UpdateProgressBar();

                // Show correction on the wrongly chosen button
                if (texts[index] != null)
                {
                    texts[index].text = result + "\n(Choose again)";
                }

                // Disable the wrong button
                buttons[index].interactable = false;
            }
        }

        private void UpdateTestInfo()
        {
            if (headerText != null)
                headerText.text = title;
        }

        private void UpdateProgressBar()
        {
            if (progressBar != null)
                progressBar.fillAmount = progress;
        }

        private void UpdateQuestionUI()
        {
            // Update all 6 button labels
            for (int i = 0; i < 6; i++)
            {
                if (texts[i] != null)
                    texts[i].text = labels[i];
                if (buttons[i] != null)
                    buttons[i].interactable = true;
            }

            UpdateProgressBar();

            // Select the question button (avoids visual bias toward any answer)
            if (es != null && buttons[0] != null)
                es.SetSelectedGameObject(buttons[0].gameObject);
        }

        private void GoToResults()
        {
            SceneManager.LoadScene(5); // S5Results
        }

        private void GoToControl()
        {
            SceneManager.LoadScene(2); // S2Control
        }

        private void Update()
        {
            // Allow aborting the test
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                data.SaveResult();
                SceneManager.LoadScene(2); // S2Control
            }
        }
    }
}
