using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Results scene (S5Results). Displays saved test results in a scrollable list.
    /// Supports sorting (by time, rating, topic) and filtering (all, best per topic).
    /// Each result item can be clicked to show full details in a dialog.
    /// </summary>
    public class ResultsScript : MonoBehaviour
    {
        public DataScript data;
        public Button resultItemPrefab;
        public DialogWindowScript dialogWindow;

        public enum SortMode { ByTime, ByRating, ByTopic }
        public enum FilterMode { All, BestPerTopic }

        private SortMode currentSort = SortMode.ByTime;
        private FilterMode currentFilter = FilterMode.All;

        private void Start()
        {
            ResolveReferences();
            if (data == null)
                return;

            RefreshResults();
        }

        /// <summary>
        /// Rebuilds the results list with current sort/filter settings.
        /// </summary>
        public void RefreshResults()
        {
            // Clear existing items
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);

            // Get filtered and sorted results
            List<TestInfo> displayResults = GetDisplayResults();

            foreach (TestInfo result in displayResults)
            {
                Button btn = resultItemPrefab != null
                    ? Instantiate(resultItemPrefab, transform)
                    : RuntimeUIFactory.CreateListButton(transform, FormatResultSummary(result));
                btn.transform.localScale = Vector3.one;

                // Set label text
                Text label = btn.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.text = FormatResultSummary(result);
                }

                // Wire up click → show dialog with full details
                TestInfo captured = result;
                btn.onClick.AddListener(() => ShowResultDetail(captured));
            }
        }

        private List<TestInfo> GetDisplayResults()
        {
            List<TestInfo> results = new List<TestInfo>(data.Results);

            if (currentFilter == FilterMode.BestPerTopic)
            {
                // Keep only the best result per topic + test type
                results = results
                    .GroupBy(r => r.Topics + "_" + r.Type)
                    .Select(g => g.OrderByDescending(r => r.Rating).First())
                    .ToList();
            }

            // Sort
            switch (currentSort)
            {
                case SortMode.ByTime:
                    results.Sort((a, b) => string.Compare(b.StartTime, a.StartTime));
                    break;
                case SortMode.ByRating:
                    results.Sort((a, b) => b.Rating.CompareTo(a.Rating));
                    break;
                case SortMode.ByTopic:
                    results.Sort((a, b) =>
                    {
                        int cmp = string.Compare(a.Topics, b.Topics);
                        if (cmp == 0)
                            cmp = string.Compare(a.StartTime, b.StartTime);
                        return cmp;
                    });
                    break;
            }

            return results;
        }

        private string FormatResultSummary(TestInfo r)
        {
            string typeName = r.Type switch
            {
                0 => "En→Ru",
                1 => "Ru→En",
                2 => "Au→Ru",
                _ => "?"
            };
            return $"{r.StartTime}  [{typeName}]  {r.Rating * 100:f1}%  ({r.Mark})\n{r.Topics}";
        }

        private void ShowResultDetail(TestInfo result)
        {
            if (dialogWindow != null)
            {
                string detail = $"Date: {result.StartTime}\n" +
                                $"Type: {(result.Type == 0 ? "En→Ru" : result.Type == 1 ? "Ru→En" : "Au→Ru")}\n" +
                                $"Level: {result.Level + 1}\n" +
                                $"Topics: {result.Topics}\n" +
                                $"Words: {result.WordCount}\n" +
                                $"Questions: {result.Questions}\n" +
                                $"Correct: {result.Answers}\n" +
                                $"Errors: {result.Errors}\n" +
                                $"Rating: {result.Rating * 100:f2}%\n" +
                                $"Grade: {result.Mark}";

                dialogWindow.Show("Test Result Detail", detail);
            }
            else
            {
                Debug.Log(FormatResultSummary(result));
            }
        }

        // --- Sort & Filter methods (called from dropdown menu) ---

        public void SetSortMode(int mode)
        {
            currentSort = (SortMode)mode;
            RefreshResults();
        }

        public void SetFilterMode(int mode)
        {
            currentFilter = (FilterMode)mode;
            RefreshResults();
        }

        public SortMode GetSortMode() => currentSort;
        public FilterMode GetFilterMode() => currentFilter;

        private void ResolveReferences()
        {
            if (data == null)
                data = Resources.Load<DataScript>("GameData");
            if (resultItemPrefab == null)
            {
                var prefab = Resources.Load<GameObject>("Prefabs/ResultItem");
                if (prefab != null)
                    resultItemPrefab = prefab.GetComponent<Button>();
            }
            if (dialogWindow == null)
                dialogWindow = FindObjectOfType<DialogWindowScript>(true);
            if (dialogWindow == null)
                dialogWindow = RuntimeUIFactory.CreateDialogWindow();
        }
    }
}
