namespace EnglishWords
{
    /// <summary>
    /// Centralized resource path constants for the EnglishWords application.
    /// </summary>
    public static class ResourcePaths
    {
        public const string DataFolder        = "Data";
        public const string SoundsFolder      = "Sounds";
        public const string HelpFileName      = "help";
        public const string MainButtonPrefab  = "MainButton";
        public const string MainTogglePrefab  = "MainToggle";
        public const string HeaderPrefab      = "Header";
        public const string ResultItemPrefab  = "ResultItem";
        public const string DialogWindowPrefab = "DialogWindow";
        public const string DropdownMenuPrefab = "DropdownMenu";
        public const string GameDataAsset     = "GameData";

        /// <summary>
        /// Builds the resource path for a sound file: "Sounds/{level}/{id}"
        /// </summary>
        public static string SoundPath(int level, string audioId)
        {
            return $"{SoundsFolder}/{level}/{audioId}";
        }

        /// <summary>
        /// Builds the resource path for a data file: "Data/{topicName}"
        /// </summary>
        public static string DataPath(string topicName)
        {
            return $"{DataFolder}/{topicName}";
        }
    }
}
