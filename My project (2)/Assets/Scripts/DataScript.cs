using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EnglishWords
{
    /// <summary>
    /// Central ScriptableObject for the EnglishWords application.
    /// Manages all global state: levels, topics, words, test configuration, results,
    /// and audio playback. Persists serializable fields across sessions.
    /// </summary>
    [CreateAssetMenu(fileName = "GameData", menuName = "Game Data", order = 51)]
    public class DataScript : ScriptableObject
    {
        #region Serialized Fields

        [SerializeField] public int level;
        [SerializeField] private List<string> data;          // All topic resource names
        [SerializeField] private List<string> topics;        // Topics for current level
        [SerializeField] private List<WordInfo> words;       // Words for selected topic(s)

        [Header("Test Configuration")]
        public int TestType;                                  // 0=En→Ru, 1=Ru→En, 2=Au→Ru
        public int CurrentTopicIndex;                         // For Learn mode navigation
        public string[] testTopics = new string[4];          // Selected topic sets per level

        [Header("Results")]
        [SerializeField] private List<TestInfo> results = new List<TestInfo>();

        [Header("Settings / Options")]
        public bool OptAudioEnRu;                            // Auto-play audio in En→Ru tests
        public int OptTopicsDisplayMode;                      // Topic name display variant
        public int OptFontSize = 9;                           // Dynamic font size (default 9)

        #endregion

        #region Level and Topic Management

        /// <summary>
        /// Initializes data on first access. Loads all Data resources and sets current level topics.
        /// </summary>
        private void OnEnable()
        {
            Initialize();
        }

        public void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            EnsureLists();
            if (data == null || data.Count == 0)
            {
                data = new List<string>(
                    Resources.LoadAll<TextAsset>(ResourcePaths.DataFolder)
                        .Select(e => e.name)
                        .OrderBy(e => e, StringComparer.OrdinalIgnoreCase)
                );
            }
            SetLevel(Mathf.Clamp(level, 0, 3));
        }

        private void EnsureLists()
        {
            if (data == null)
                data = new List<string>();
            if (topics == null)
                topics = new List<string>();
            if (words == null)
                words = new List<WordInfo>();
            if (results == null)
                results = new List<TestInfo>();
            if (testTopics == null || testTopics.Length != 4)
            {
                string[] previous = testTopics;
                testTopics = new string[4];
                if (previous != null)
                {
                    for (int i = 0; i < Mathf.Min(previous.Length, testTopics.Length); i++)
                        testTopics[i] = previous[i];
                }
            }
        }

        /// <summary>
        /// The current difficulty level (0-based: 0=Level1, 1=Level2, 2=Level3, 3=Level4).
        /// </summary>
        public int Level => level;

        /// <summary>
        /// Changes the current level and rebuilds the topic list.
        /// </summary>
        public void SetLevel(int newLevel)
        {
            EnsureLists();
            level = Mathf.Clamp(newLevel, 0, 3);
            if (data != null)
            {
                topics = new List<string>(
                    data.Where(e => e.StartsWith((level + 1) + "."))
                        .OrderBy(e => e, StringComparer.OrdinalIgnoreCase)
                );
            }
        }

        /// <summary>
        /// Number of topics available at the current level.
        /// </summary>
        public int TopicCount => (topics != null) ? topics.Count : 0;

        /// <summary>
        /// Returns the display-friendly name of the topic at index i
        /// (strips the level prefix like "1.").
        /// </summary>
        public string Topic(int i)
        {
            if (topics == null || i < 0 || i >= topics.Count)
                return "";
            return FormatTopicName(topics[i].Substring(2)); // Remove "L." prefix
        }

        private string FormatTopicName(string topicName)
        {
            if (OptTopicsDisplayMode == 0)
                return topicName;

            string numberPrefix = "";
            string title = topicName;
            int dotIndex = topicName.IndexOf('.');
            if (dotIndex >= 0 && dotIndex < topicName.Length - 1)
            {
                numberPrefix = topicName.Substring(0, dotIndex + 1);
                title = topicName.Substring(dotIndex + 1).Trim();
            }

            int openIndex = title.LastIndexOf('(');
            int closeIndex = title.LastIndexOf(')');
            string russian = openIndex > 0 ? title.Substring(0, openIndex).Trim() : title;
            string english = (openIndex >= 0 && closeIndex > openIndex)
                ? title.Substring(openIndex + 1, closeIndex - openIndex - 1).Trim()
                : title;

            if (OptTopicsDisplayMode == 1)
                return numberPrefix + russian;
            if (OptTopicsDisplayMode == 2)
                return numberPrefix + english;

            return topicName;
        }

        #endregion

        #region Word Loading and Access

        /// <summary>
        /// Loads words from the data file for the topic at topicIndex.
        /// If reset is false (for multi-topic tests), appends to existing list.
        /// </summary>
        public void GetWords(int topicIndex, bool reset = true)
        {
            EnsureLists();
            if (reset && words != null)
                words.Clear();

            if (topics == null || topicIndex < 0 || topicIndex >= topics.Count)
                return;

            TextAsset asset = Resources.Load<TextAsset>(ResourcePaths.DataPath(topics[topicIndex]));
            if (asset == null)
                return;

            string text = asset.text;

            foreach (string str in text.Split('\n'))
            {
                string[] w = str.Trim().Split('#');
                if (w.Length == 3)
                    words.Add(new WordInfo(w));
            }
        }

        /// <summary>
        /// Number of words currently loaded.
        /// </summary>
        public int WordCount => (words != null) ? words.Count : 0;

        /// <summary>
        /// Returns a formatted display string for the word at index i.
        /// </summary>
        public string Word(int i)
        {
            if (words == null || i < 0 || i >= words.Count)
                return "";
            return $"{words[i].En}  \u2013  {words[i].Ru}";
        }

        #endregion

        #region Audio Playback

        /// <summary>
        /// Plays the audio file associated with the word at wordIndex.
        /// Creates or reuses a scene AudioSource and reports missing clips.
        /// </summary>
        public void PlayAudio(int wordIndex)
        {
            if (words == null || wordIndex < 0 || wordIndex >= words.Count)
                return;

            WordInfo word = words[wordIndex];
            AudioSource audio = GetAudioSource();
            if (audio == null)
            {
                Debug.LogWarning("Cannot play word audio: no AudioSource is available in the scene.");
                return;
            }

            AudioClip clip = LoadWordAudioClip(word, out string resourcePath);
            if (clip == null)
            {
                Debug.LogWarning(
                    $"Cannot find audio clip for '{word.En}'. Tried Resources/{resourcePath}.mp3");
                return;
            }

            audio.mute = false;
            audio.volume = 1f;
            audio.spatialBlend = 0f;
            audio.Stop();
            audio.PlayOneShot(clip);
        }

        private AudioSource GetAudioSource()
        {
            Camera camera = Camera.main;
            if (camera != null)
            {
                EnsureAudioListener(camera);
                return camera.GetComponent<AudioSource>() ?? camera.gameObject.AddComponent<AudioSource>();
            }

            AudioSource existing = FindObjectOfType<AudioSource>();
            if (existing != null)
            {
                EnsureAudioListener(null);
                return existing;
            }

            var audioObject = new GameObject("WordAudioSource");
            EnsureAudioListener(null);
            return audioObject.AddComponent<AudioSource>();
        }

        private void EnsureAudioListener(Camera camera)
        {
            if (FindObjectOfType<AudioListener>() != null)
                return;

            if (camera != null)
            {
                camera.gameObject.AddComponent<AudioListener>();
                return;
            }

            var listenerObject = new GameObject("AudioListener");
            listenerObject.AddComponent<AudioListener>();
        }

        private AudioClip LoadWordAudioClip(WordInfo word, out string resourcePath)
        {
            string audioId = NormalizeAudioId(word.Au);
            int primaryLevel = word.AudioLevel > 0 ? word.AudioLevel : level + 1;

            resourcePath = ResourcePaths.SoundPath(primaryLevel, audioId);
            AudioClip clip = Resources.Load<AudioClip>(resourcePath);
            if (clip != null)
                return clip;

            string paddedAudioId = PadSmallNumericAudioId(audioId);
            if (paddedAudioId != audioId)
            {
                string paddedPath = ResourcePaths.SoundPath(primaryLevel, paddedAudioId);
                clip = Resources.Load<AudioClip>(paddedPath);
                if (clip != null)
                {
                    resourcePath = paddedPath;
                    return clip;
                }
            }

            for (int candidateLevel = 1; candidateLevel <= 4; candidateLevel++)
            {
                if (candidateLevel == primaryLevel)
                    continue;

                string candidatePath = ResourcePaths.SoundPath(candidateLevel, audioId);
                clip = Resources.Load<AudioClip>(candidatePath);
                if (clip != null)
                {
                    resourcePath = candidatePath;
                    return clip;
                }

                if (paddedAudioId != audioId)
                {
                    candidatePath = ResourcePaths.SoundPath(candidateLevel, paddedAudioId);
                    clip = Resources.Load<AudioClip>(candidatePath);
                    if (clip != null)
                    {
                        resourcePath = candidatePath;
                        return clip;
                    }
                }
            }

            return null;
        }

        private string NormalizeAudioId(string audioId)
        {
            if (string.IsNullOrWhiteSpace(audioId))
                return "";

            string normalized = audioId.Trim().Replace('\\', '/');
            int slashIndex = normalized.LastIndexOf('/');
            if (slashIndex >= 0 && slashIndex < normalized.Length - 1)
                normalized = normalized.Substring(slashIndex + 1);

            return normalized;
        }

        private string PadSmallNumericAudioId(string audioId)
        {
            if (int.TryParse(audioId, out int numericId) && numericId >= 0 && numericId < 10)
                return numericId.ToString("00");
            return audioId;
        }

        #endregion

        #region Test Engine

        // Non-serialized test runtime state
        private List<int> remainInd = new List<int>();
        private TestInfo test;
        private int predInd;
        private int ppredInd;
        private bool testResultSaved;
        private System.Random r = new System.Random();

        [SerializeField] private List<int> testInd = new List<int>(); // Debug-visible

        /// <summary>
        /// Returns the currently selected test topics as a pipe-separated string.
        /// </summary>
        public string TestTopicsToString()
        {
            if (level < 0 || level >= testTopics.Length)
                return "";
            return testTopics[level] ?? "";
        }

        public string TestTopicsDisplayString()
        {
            List<string> names = new List<string>();
            foreach (int topicIndex in TestTopics)
            {
                string name = Topic(topicIndex);
                if (!string.IsNullOrEmpty(name))
                    names.Add(name);
            }
            return string.Join(", ", names);
        }

        public bool HasActiveTest => test != null && words != null && words.Count > 0 && remainInd != null;
        public bool IsTestComplete =>
            HasActiveTest && (remainInd.Count == 0 || test.Answers >= test.Questions);

        /// <summary>
        /// Parses the TestTopics string into a SortedSet of topic indices.
        /// Used by ControlScript for toggle state management.
        /// </summary>
        public SortedSet<int> TestTopics
        {
            get
            {
                SortedSet<int> set = new SortedSet<int>();
                string s = TestTopicsToString();
                if (string.IsNullOrEmpty(s))
                    return set;
                foreach (string item in s.Split(','))
                {
                    if (int.TryParse(item.Trim(), out int ind))
                        set.Add(ind);
                }
                return set;
            }
            set
            {
                if (level < 0 || level >= testTopics.Length)
                    return;
                testTopics[level] = string.Join(",", value);
            }
        }

        #region Test Flow Methods

        /// <summary>
        /// Initializes the test: loads words for selected topics, builds the 2x question queue.
        /// </summary>
        public void InitTest()
        {
            EnsureLists();
            words.Clear();
            foreach (int ind in TestTopics)
                GetWords(ind, false);

            remainInd.Clear();
            remainInd.AddRange(Enumerable.Range(0, words.Count));
            remainInd.AddRange(Enumerable.Range(0, words.Count));

            test = new TestInfo(this);
            testResultSaved = false;
            predInd = -1;
            ppredInd = -1;
        }

        /// <summary>
        /// Prepares the next question. Fills the labels array with question text and 5 choices.
        /// Returns false when the test is complete.
        /// </summary>
        public bool NextQuestion(string[] labels, out string title, out float progress)
        {
            if (labels == null || labels.Length < 6)
                labels = new string[6];

            if (test == null || words == null || words.Count == 0)
            {
                title = "No words selected for this test.";
                progress = 0f;
                for (int i = 0; i < labels.Length; i++)
                    labels[i] = "";
                return false;
            }

            if (IsTestComplete)
            {
                title = $"Final Rating: {test.Rating * 100:f2}\nGrade: {test.Mark}";
                progress = 1f;
                return false;
            }

            title = GetTitle();
            progress = GetProgress();

            // Select next word, avoiding consecutive repeats
            int q = -1;
            for (int i = 0; i < 10; i++)
            {
                q = r.Next(remainInd.Count);
                if (remainInd[q] != predInd && remainInd[q] != ppredInd)
                    break;
            }
            int qInd = remainInd[q];

            remainInd.RemoveAt(q);
            ppredInd = predInd;
            predInd = qInd;

            // Build the 5-choice answer set
            testInd.Clear();
            testInd.Add(qInd);
            int wrongChoiceCount = Mathf.Min(4, Mathf.Max(0, words.Count - 1));
            for (int i = 0; i < wrongChoiceCount; i++)
            {
                int ind = r.Next(words.Count);
                while (testInd.Contains(ind))
                    ind = r.Next(words.Count);
                testInd.Add(ind);
            }
            while (testInd.Count < 5)
                testInd.Add(qInd);
            testInd.Insert(r.Next(1, 6), qInd);

            // Fill labels based on test type
            if (TestType == 1)  // Ru → En
            {
                labels[0] = words[qInd].Ru;
                for (int i = 1; i < 6; i++)
                    labels[i] = words[testInd[i]].En;
            }
            else  // En → Ru (0) or Au → Ru (2)
            {
                labels[0] = (TestType == 0) ? words[qInd].En : "[Audio]";
                if (TestType == 2 || (TestType == 0 && OptAudioEnRu))
                    PlayAudio(qInd);
                for (int i = 1; i < 6; i++)
                    labels[i] = words[testInd[i]].Ru;
            }

            return true;
        }

        /// <summary>
        /// Checks the user's answer. Returns an empty string on correct answer,
        /// or a correction hint string on wrong answer.
        /// </summary>
        public string CheckAnswer(int ansInd, ref string title, ref float progress)
        {
            if (test == null || testInd == null || testInd.Count < 6 || ansInd < 1 || ansInd >= testInd.Count)
                return "";

            // ansInd is 1..5, mapping to testInd[1]..testInd[5];
            // the correct answer is testInd[0]
            if (testInd[ansInd] == testInd[0])
            {
                test.Answers++;
                return "";
            }

            test.Errors++;
            test.Questions += 2;
            remainInd.Add(testInd[ansInd]);   // Re-add the wrongly chosen word
            remainInd.Add(testInd[0]);         // Re-add the correct word

            title = GetTitle();
            progress = GetProgress();

            if (TestType == 2)
                PlayAudio(testInd[ansInd]);

            // Build correction hint
            if (TestType == 1)
                return $"{words[testInd[ansInd]].En}  \u2013  {words[testInd[ansInd]].Ru}";
            return $"{words[testInd[ansInd]].Ru}  \u2013  {words[testInd[ansInd]].En}";
        }

        /// <summary>
        /// Saves the current test result if rating meets the minimum threshold (60%).
        /// </summary>
        public void SaveResult()
        {
            EnsureLists();
            if (!testResultSaved && IsTestComplete && test.Rating >= 0.6f)
            {
                results.Add(test);
                testResultSaved = true;
            }
        }

        public void AdditionalTestAction()
        {
            if (testInd != null && testInd.Count > 0 && TestType != 1)
                PlayAudio(testInd[0]);
        }

        #endregion

        #region Test Helpers

        private string GetTitle()
        {
            return $"Question {test.Answers + 1} of {test.Questions}\nRating: {test.Rating * 100:f2}%";
        }

        private float GetProgress()
        {
            return (float)test.Answers / test.Questions;
        }

        #endregion

        #endregion

        #region Result History Access

        /// <summary>
        /// The list of all saved test results.
        /// </summary>
        public List<TestInfo> Results
        {
            get
            {
                EnsureLists();
                return results;
            }
        }

        /// <summary>
        /// Number of saved results.
        /// </summary>
        public int ResultCount
        {
            get
            {
                EnsureLists();
                return results.Count;
            }
        }

        /// <summary>
        /// Returns the TestInfo at the given index.
        /// </summary>
        public TestInfo GetResult(int i)
        {
            EnsureLists();
            if (results == null || i < 0 || i >= results.Count)
                return null;
            return results[i];
        }

        /// <summary>
        /// Clears all saved results.
        /// </summary>
        public void ClearResults()
        {
            EnsureLists();
            results.Clear();
        }

        #endregion
    }
}
