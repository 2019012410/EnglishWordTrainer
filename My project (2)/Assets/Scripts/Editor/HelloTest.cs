using UnityEditor;
using UnityEngine;

namespace EnglishWords.Editor
{
    /// <summary>
    /// Minimal diagnostic script. If Tools > EnglishWords > Hello appears,
    /// Editor scripts are compiling correctly.
    /// </summary>
    public static class HelloTest
    {
        [MenuItem("Tools/EnglishWords/Hello (Test)")]
        public static void Hello()
        {
            Debug.Log("EnglishWords Editor scripts compiled successfully!");
            EditorUtility.DisplayDialog("EnglishWords", "Editor scripts are working!", "OK");
        }
    }
}
