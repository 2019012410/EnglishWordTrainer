using UnityEngine;

namespace EnglishWords
{
    /// <summary>
    /// Dropdown menu for the Results scene. Provides sort and filter commands.
    /// Extends the abstract MenuScript base class.
    /// </summary>
    public class ResultsMenuScript : MenuScript
    {
        public ResultsScript resultsScript;

        private int currentSortIndex;
        private int currentFilterIndex;

        private void Start()
        {
            // Hide menu initially
            if (menuPanel != null)
                menuPanel.SetActive(false);
        }

        public override void BuildMenu()
        {
            RefreshCommands();
            base.BuildMenu();
        }

        private void RefreshCommands()
        {
            Commands.Clear();

            // Sort commands
            Commands.Add(new MenuCommand("Sort by Time",
                selected: resultsScript.GetSortMode() == ResultsScript.SortMode.ByTime));
            Commands.Add(new MenuCommand("Sort by Rating",
                selected: resultsScript.GetSortMode() == ResultsScript.SortMode.ByRating));
            Commands.Add(new MenuCommand("Sort by Topic",
                selected: resultsScript.GetSortMode() == ResultsScript.SortMode.ByTopic));

            // Filter commands
            Commands.Add(new MenuCommand("---", enabled: false));
            Commands.Add(new MenuCommand("Show All Results",
                selected: resultsScript.GetFilterMode() == ResultsScript.FilterMode.All));
            Commands.Add(new MenuCommand("Show Best Results",
                selected: resultsScript.GetFilterMode() == ResultsScript.FilterMode.BestPerTopic));
        }

        protected override void ExecuteCommand(int index)
        {
            if (resultsScript == null) return;

            // Sort commands (indices 0-2)
            if (index <= 2)
            {
                resultsScript.SetSortMode(index);
            }
            // Filter commands (indices 4-5, after separator at index 3)
            else if (index == 4)
            {
                resultsScript.SetFilterMode(0); // All
            }
            else if (index == 5)
            {
                resultsScript.SetFilterMode(1); // Best
            }
        }
    }
}
