using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Control — Test Setup scene (S2Control).
    /// Allows configuring test type, level, and topic selection before starting a test.
    /// </summary>
    public class ControlScript : MonoBehaviour
    {
        public DataScript data;
        public Toggle mainToggle;
        public ToggleGroup toggleGroup;

        private SortedSet<int> checkedItems;
        private Button hRButton;
        private Button startButton;

        private void Start()
        {
            ResolveReferences();
            if (data == null)
                return;

            // Get right header button reference for enabling/disabling
            hRButton = GameObject.Find("HRButton")?.GetComponent<Button>();
            startButton = GameObject.Find("StartButton")?.GetComponent<Button>();
            if (startButton != null)
            {
                startButton.onClick.RemoveListener(OnStartTest);
                startButton.onClick.AddListener(OnStartTest);
            }

            // Configure test type toggles
            ConfigureTestTypeToggles();

            // Get checked topics from data
            checkedItems = data.TestTopics;

            // Create topic toggle list
            CreateTopicToggles();

            // Restore scrollbar state
            RestoreScrollbarState();
        }

        private void ConfigureTestTypeToggles()
        {
            Transform togglePanel = GameObject.Find("TogglePanel")?.transform;
            if (togglePanel == null) return;

            // Set the current test type toggle as active
            if (data.TestType < togglePanel.childCount)
            {
                Toggle t = togglePanel.GetChild(data.TestType).GetComponent<Toggle>();
                if (t != null) t.isOn = true;
            }

            // Wire up handlers with proper closure capture (via helper method)
            for (int i = 0; i < 3 && i < togglePanel.childCount; i++)
            {
                SetToggleHandler(togglePanel.GetChild(i).GetComponent<Toggle>(), i);
            }
        }

        /// <summary>
        /// Helper to avoid closure-over-loop-variable issue in C# lambdas.
        /// </summary>
        private void SetToggleHandler(Toggle t, int typeIndex)
        {
            if (t == null)
                return;

            t.onValueChanged.AddListener(b =>
            {
                if (b) data.TestType = typeIndex;
            });
        }

        private void CreateTopicToggles()
        {
            for (int i = 0; i < data.TopicCount; i++)
            {
                Toggle t = mainToggle != null
                    ? Instantiate(mainToggle, transform)
                    : RuntimeUIFactory.CreateListToggle(transform, data.Topic(i));
                Text label = t.GetComponentInChildren<Text>();
                if (label != null)
                    label.text = data.Topic(i);

                t.transform.localScale = Vector3.one;

                // Set initial state from saved topics
                if (checkedItems.Contains(i))
                    t.isOn = true;

                // Wire up toggle handler
                SetItemHandler(t, i);
            }

            // Update header button state
            UpdateHeaderButton();
        }

        /// <summary>
        /// Helper to avoid closure-over-loop-variable issue.
        /// </summary>
        private void SetItemHandler(Toggle t, int itemIndex)
        {
            t.onValueChanged.AddListener(b =>
            {
                if (b)
                    checkedItems.Add(itemIndex);
                else
                    checkedItems.Remove(itemIndex);

                data.TestTopics = checkedItems;
                UpdateHeaderButton();
            });
        }

        private void UpdateHeaderButton()
        {
            if (hRButton != null)
                hRButton.interactable = checkedItems.Count > 0;
            if (startButton != null)
                startButton.interactable = checkedItems.Count > 0;
        }

        private void RestoreScrollbarState()
        {
            // Save scrollbar position for when user returns to this scene
        }

        private void OnDestroy()
        {
            // State is already saved via data.TestTopics in real-time
        }

        /// <summary>
        /// Called by the Start Test button. Initializes and navigates to S7Control2.
        /// </summary>
        public void OnStartTest()
        {
            if (checkedItems.Count == 0) return; // Safety check
            data.InitTest();
            SceneManager.LoadScene(3); // S7Control2
        }

        private void ResolveReferences()
        {
            if (data == null)
                data = Resources.Load<DataScript>("GameData");
            if (mainToggle == null)
            {
                var prefab = Resources.Load<GameObject>("Prefabs/MainToggle");
                if (prefab != null)
                    mainToggle = prefab.GetComponent<Toggle>();
            }
            if (toggleGroup == null)
                toggleGroup = GameObject.Find("TogglePanel")?.GetComponent<ToggleGroup>();
        }
    }
}
