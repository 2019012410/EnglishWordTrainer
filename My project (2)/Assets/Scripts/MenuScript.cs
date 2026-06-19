using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Represents a single command in a dropdown menu.
    /// </summary>
    [System.Serializable]
    public class MenuCommand
    {
        public string Label;
        public bool IsEnabled = true;
        public bool IsSelected;

        public MenuCommand(string label, bool enabled = true, bool selected = false)
        {
            Label = label;
            IsEnabled = enabled;
            IsSelected = selected;
        }
    }

    /// <summary>
    /// Abstract base class for dropdown menus.
    /// Subclass and override ExecuteCommand to define menu behavior.
    /// </summary>
    public abstract class MenuScript : MonoBehaviour
    {
        [Header("Prefab References")]
        public Button menuItemPrefab;
        public GameObject menuPanel;

        protected List<MenuCommand> Commands = new List<MenuCommand>();
        protected List<Button> menuButtons = new List<Button>();

        /// <summary>
        /// Builds the menu from the current list of commands.
        /// </summary>
        public virtual void BuildMenu()
        {
            ClearMenu();
            menuPanel.SetActive(true);

            foreach (MenuCommand cmd in Commands)
            {
                Button btn = Instantiate(menuItemPrefab, menuPanel.transform);
                Text label = btn.GetComponentInChildren<Text>();
                if (label != null)
                {
                    string prefix = cmd.IsSelected ? "* " : "  ";
                    label.text = prefix + cmd.Label;
                }
                btn.interactable = cmd.IsEnabled;

                int index = menuButtons.Count;
                btn.onClick.AddListener(() => OnCommandClicked(index));

                // Gray out disabled commands
                if (!cmd.IsEnabled && label != null)
                    label.color = Color.gray;

                menuButtons.Add(btn);
            }
        }

        /// <summary>
        /// Clears all menu items from the panel.
        /// </summary>
        public void ClearMenu()
        {
            foreach (Button btn in menuButtons)
            {
                if (btn != null)
                    Destroy(btn.gameObject);
            }
            menuButtons.Clear();
        }

        /// <summary>
        /// Hides the menu panel.
        /// </summary>
        public void Hide()
        {
            if (menuPanel != null)
                menuPanel.SetActive(false);
        }

        /// <summary>
        /// Shows the menu panel and rebuilds it.
        /// </summary>
        public void Show()
        {
            BuildMenu();
        }

        /// <summary>
        /// Toggles the menu visibility.
        /// </summary>
        public void Toggle()
        {
            if (menuPanel != null && menuPanel.activeSelf)
                Hide();
            else
                Show();
        }

        private void OnCommandClicked(int index)
        {
            if (index >= 0 && index < Commands.Count && Commands[index].IsEnabled)
            {
                ExecuteCommand(index);
                Hide();
            }
        }

        /// <summary>
        /// Override to define what happens when a command is selected.
        /// </summary>
        protected abstract void ExecuteCommand(int index);
    }
}
