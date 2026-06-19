using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Learn — Word List scene (S6Learn2).
    /// Displays all words for the selected topic with audio playback on click.
    /// </summary>
    public class Learn2Script : MonoBehaviour
    {
        public DataScript data;
        public Button mainButton;

        private void Start()
        {
            ResolveReferences();
            if (data == null)
                return;

            // Load words for the selected topic
            data.GetWords(data.CurrentTopicIndex);

            // Set header title to the topic name
            Text hText = GameObject.Find("HText")?.GetComponent<Text>();
            if (hText != null)
                hText.text = data.Topic(data.CurrentTopicIndex);

            // Create word buttons
            for (int i = 0; i < data.WordCount; i++)
            {
                Button b = mainButton != null
                    ? Instantiate(mainButton, transform)
                    : RuntimeUIFactory.CreateListButton(transform, data.Word(i));
                Text label = b.GetComponentInChildren<Text>();
                if (label != null)
                    label.text = data.Word(i);
                b.transform.localScale = Vector3.one;

                int wordIndex = i;
                b.onClick.AddListener(() => data.PlayAudio(wordIndex));
            }

            // Select the first button
            EventSystem es = GameObject.Find("EventSystem")?.GetComponent<EventSystem>();
            if (es != null && transform.childCount > 0)
                es.SetSelectedGameObject(transform.GetChild(0).gameObject);

            // Ensure Main Camera has AudioSource
            if (Camera.main != null && Camera.main.GetComponent<AudioSource>() == null)
                Camera.main.gameObject.AddComponent<AudioSource>();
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
