using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Attached to the MainButton prefab. Handles click behavior based on the active scene:
    /// - Scene 1 (S1Learn): navigates to S6Learn2 with the selected topic
    /// - Scene 6 (S6Learn2): plays audio for the selected word
    /// </summary>
    public class MainButtonScript : MonoBehaviour, ISelectHandler
    {
        public DataScript data;

        public void OnClickHandler()
        {
            if (data == null) return;

            int index = transform.GetSiblingIndex();
            int sceneIndex = SceneManager.GetActiveScene().buildIndex;

            switch (sceneIndex)
            {
                case 1: // S1Learn: select topic → go to word list
                    data.CurrentTopicIndex = index;
                    SceneManager.LoadScene(6);
                    break;

                case 6: // S6Learn2: play audio for selected word
                    data.PlayAudio(index);
                    break;
            }
        }

        public void OnSelect(BaseEventData eventData)
        {
            // Optional: update data.S1ItemIndex for scroll position tracking
        }
    }
}
