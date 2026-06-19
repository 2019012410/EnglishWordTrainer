using UnityEngine;

namespace EnglishWords
{
    /// <summary>
    /// Dropdown menu for the Header. Provides navigation commands.
    /// Extends the abstract MenuScript base class.
    /// </summary>
    public class HeaderMenuScript : MenuScript
    {
        public HeaderScript header;

        private void Start()
        {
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

            Commands.Add(new MenuCommand("Main Menu"));
            Commands.Add(new MenuCommand("Learn"));
            Commands.Add(new MenuCommand("Control"));
            Commands.Add(new MenuCommand("Results"));
            Commands.Add(new MenuCommand("---", enabled: false));
            Commands.Add(new MenuCommand("Settings"));
            Commands.Add(new MenuCommand("Help"));
            Commands.Add(new MenuCommand("---", enabled: false));
            Commands.Add(new MenuCommand("Exit"));
        }

        protected override void ExecuteCommand(int index)
        {
            if (header == null) return;

            switch (index)
            {
                case 0: header.LoadScene(0); break;  // Main
                case 1: header.LoadScene(1); break;  // Learn
                case 2: header.LoadScene(2); break;  // Control
                case 3: header.LoadScene(5); break;  // Results
                case 5: header.LoadScene(4); break;  // Settings
                case 6: header.LoadScene(7); break;  // Help
                case 8: header.OnClickHandler(-1); break; // Exit
            }
        }
    }
}
