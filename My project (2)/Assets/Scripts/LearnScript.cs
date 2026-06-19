using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Learn — Topic Selection scene (S1Learn).
    /// Displays a level dropdown and a dynamically generated topic button list.
    /// </summary>
    public class LearnScript : MonoBehaviour
    {
        public DataScript data;
        public Button mainButton;

        private void Start()
        {
            ResolveReferences();
            if (data == null)
                return;

            // Configure the level dropdown
            Dropdown dropdown = GameObject.Find("MainDropdown")?.GetComponent<Dropdown>();
            if (dropdown != null)
            {
                dropdown.value = data.Level;
                dropdown.onValueChanged.AddListener(OnLevelChanged);
            }

            // Dynamically create topic buttons
            CreateTopicButtons();

            // Select the first button
            EventSystem es = GameObject.Find("EventSystem")?.GetComponent<EventSystem>();
            if (es != null && transform.childCount > 0)
                es.SetSelectedGameObject(transform.GetChild(0).gameObject);
        }

        private void CreateTopicButtons()
        {
            // Remove existing buttons first
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);

            for (int i = 0; i < data.TopicCount; i++)
            {
                Button b = mainButton != null
                    ? Instantiate(mainButton, transform)
                    : RuntimeUIFactory.CreateListButton(transform, data.Topic(i));
                Text label = b.GetComponentInChildren<Text>();
                if (label != null)
                    label.text = data.Topic(i);
                b.transform.localScale = Vector3.one;

                int topicIndex = i;
                b.onClick.AddListener(() => OnTopicSelected(topicIndex));
            }
        }

        private void OnLevelChanged(int newLevel)
        {
            if (newLevel != data.Level)
            {
                data.SetLevel(newLevel);
                SceneManager.LoadScene(1); // Reload S1Learn to refresh
            }
        }

        private void OnTopicSelected(int index)
        {
            data.CurrentTopicIndex = index;
            SceneManager.LoadScene(6); // S6Learn2
        }

        private void OnDestroy()
        {
            // Save scroll position if needed
        }

        private void ResolveReferences()
        {
            if (data == null)
                data = Resources.Load<DataScript>("GameData");
            if (mainButton == null)
            {
                var prefab = Resources.Load<GameObject>("Prefabs/MainButton");
                if (prefab != null)
                    mainButton = prefab.GetComponent<Button>();
            }
        }
    }
}
