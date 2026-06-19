using System;
using UnityEngine;

namespace EnglishWords
{
    /// <summary>
    /// Serializable container for a single test session result.
    /// Supports Pipe-delimited serialization for persistent storage.
    /// </summary>
    [Serializable]
    public class TestInfo
    {
        public int Answers;
        public int Errors;
        public int Questions;
        public int Type;          // 0=En→Ru, 1=Ru→En, 2=Au→Ru
        public int Level;
        public string Topics;     // Comma-separated topic identifiers
        public int WordCount;     // Unique words in test scope
        public string StartTime;  // "yy.MM.dd HH:mm" format

        /// <summary>
        /// Creates a new TestInfo from current DataScript configuration.
        /// </summary>
        public TestInfo(DataScript data)
        {
            Answers = 0;
            Errors = 0;
            Questions = 2 * data.WordCount;
            Type = data.TestType;
            Level = data.level;
            Topics = data.TestTopicsDisplayString();
            WordCount = data.WordCount;
            StartTime = DateTime.Now.ToString("yy.MM.dd HH:mm");
        }

        /// <summary>
        /// Deserializes a TestInfo from a Pipe-delimited string.
        /// Format: Answers|Errors|Questions|Type|Level|Topics|WordCount|StartTime
        /// </summary>
        public TestInfo(string info)
        {
            string[] s = info.Split('|');
            if (s.Length != 8)
                return;
            Answers    = int.Parse(s[0]);
            Errors     = int.Parse(s[1]);
            Questions  = int.Parse(s[2]);
            Type       = int.Parse(s[3]);
            Level      = int.Parse(s[4]);
            Topics     = s[5];
            WordCount  = int.Parse(s[6]);
            StartTime  = s[7];
        }

        /// <summary>
        /// Serializes this TestInfo to a Pipe-delimited string.
        /// </summary>
        public override string ToString()
        {
            return $"{Answers}|{Errors}|{Questions}|{Type}|{Level}|{Topics}|{WordCount}|{StartTime}";
        }

        /// <summary>
        /// Computes the rating as a float in [0.0, 1.0].
        /// Formula: ((Answers - Errors) / Questions)^2 when Answers > Errors, else 0.
        /// </summary>
        public float Rating
        {
            get
            {
                if (Questions <= 0)
                    return 0f;
                if (Answers > Errors)
                    return Mathf.Pow((float)(Answers - Errors) / Questions, 2);
                return 0f;
            }
        }

        /// <summary>
        /// Converts the rating to a numeric grade (2-5).
        /// Grade 3: 60% ≤ rating < 70%
        /// Grade 4: 70% ≤ rating < 85%
        /// Grade 5: rating ≥ 85%
        /// Grade 2: rating < 60%
        /// </summary>
        public int Mark
        {
            get
            {
                float r = Rating;
                if (r < 0.6f)  return 2;
                if (r < 0.7f)  return 3;
                if (r < 0.85f) return 4;
                return 5;
            }
        }
    }
}
