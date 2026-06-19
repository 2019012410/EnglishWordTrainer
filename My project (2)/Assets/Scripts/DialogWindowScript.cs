using UnityEngine;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Reusable modal dialog window system.
    /// Uses a dedicated overlay Canvas for modal behavior.
    /// Supports customizable title, body, and button configuration.
    /// </summary>
    public class DialogWindowScript : MonoBehaviour
    {
        [Header("UI References")]
        public GameObject dialogPanel;
        public Text titleText;
        public Text bodyText;
        public Button okButton;
        public Button cancelButton;

        private System.Action onOk;
        private System.Action onCancel;
        private bool okListenerWired;
        private bool cancelListenerWired;

        private void Awake()
        {
            if (dialogPanel != null)
                dialogPanel.SetActive(false);

            WireListeners();
        }

        private void Start()
        {
            if (dialogPanel != null)
                dialogPanel.SetActive(false);

            WireListeners();
        }

        private void WireListeners()
        {
            if (okButton != null && !okListenerWired)
            {
                okButton.onClick.AddListener(OnOkClicked);
                okListenerWired = true;
            }

            if (cancelButton != null && !cancelListenerWired)
            {
                cancelButton.onClick.AddListener(OnCancelClicked);
                cancelListenerWired = true;
            }
        }

        /// <summary>
        /// Shows the dialog with a title and message.
        /// </summary>
        public void Show(string title, string body, System.Action onOkCallback = null, System.Action onCancelCallback = null)
        {
            WireListeners();

            if (titleText != null)
                titleText.text = title;
            if (bodyText != null)
                bodyText.text = body;

            onOk = onOkCallback;
            onCancel = onCancelCallback;

            if (dialogPanel != null)
                dialogPanel.SetActive(true);

            // Show cancel button only if callback is provided
            if (cancelButton != null)
                cancelButton.gameObject.SetActive(onCancelCallback != null);
        }

        /// <summary>
        /// Shows a simple message dialog with just an OK button.
        /// </summary>
        public void ShowMessage(string title, string body)
        {
            Show(title, body, null, null);
            if (cancelButton != null)
                cancelButton.gameObject.SetActive(false);
        }

        /// <summary>
        /// Hides the dialog.
        /// </summary>
        public void Hide()
        {
            if (dialogPanel != null)
                dialogPanel.SetActive(false);
        }

        private void OnOkClicked()
        {
            onOk?.Invoke();
            Hide();
        }

        private void OnCancelClicked()
        {
            onCancel?.Invoke();
            Hide();
        }
    }
}
