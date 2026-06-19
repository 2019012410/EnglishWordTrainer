using System;

namespace EnglishWords
{
    /// <summary>
    /// Represents a single vocabulary word with English text, audio file reference, and Russian translation.
    /// </summary>
    [Serializable]
    public struct WordInfo
    {
        public string En;   // English word or phrase
        public int AudioLevel;
        public string Au;   // Audio file identifier (e.g., "263")
        public string Ru;   // Russian translation

        /// <summary>
        /// Constructs a WordInfo from a split data line:
        /// [English, "level\audio_id", Russian].
        /// </summary>
        public WordInfo(string[] w)
        {
            En = (w.Length > 0) ? w[0].Trim() : "";
            AudioLevel = 0;
            Au = "";
            if (w.Length > 1)
            {
                string rawAudio = w[1].Trim();
                string[] audioParts = rawAudio.Split('\\', '/');
                if (audioParts.Length > 1)
                {
                    int.TryParse(audioParts[0], out AudioLevel);
                    Au = audioParts[1].Trim();
                }
                else
                {
                    Au = rawAudio;
                }
            }
            Ru = (w.Length > 2) ? w[2].Trim() : "";
        }
    }
}
