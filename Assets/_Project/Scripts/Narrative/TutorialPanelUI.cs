using UnityEngine;
using UnityEngine.UI; // Required for the Button component
using TMPro;
using DisOriented.Core;

namespace DisOriented.UI
{
    public class TutorialPanelUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TextMeshProUGUI tutorialTextElement;
        [SerializeField] private Button continueButton; // The UI button to close the panel

        private void Awake()
        {
            // Automatically hook up the button click event in code
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(HidePanel);
            }
        }

        private void OnEnable()
        {
            // Subscribe to the global event
            StickyNoteInteractable.OnStickyNoteClicked += ShowPanel;
        }

        private void OnDisable()
        {
            // Unsubscribe to prevent memory leaks
            StickyNoteInteractable.OnStickyNoteClicked -= ShowPanel;
        }

        private void Start()
        {
            // Ensure the panel is hidden when the game starts
            HidePanel();
        }

        private void ShowPanel(string textToShow)
        {
            tutorialTextElement.text = textToShow;
            panelRoot.SetActive(true);

            // Optional: If you want the background game to pause while reading, uncomment below:
            // if (!GameStateManager.Instance.IsPaused) GameStateManager.Instance.TogglePause();
        }

        private void HidePanel()
        {
            panelRoot.SetActive(false);

            // Optional: If you paused it above, unpause it here:
            // if (GameStateManager.Instance.IsPaused) GameStateManager.Instance.TogglePause();
        }

        private void OnDestroy()
        {
            // Clean up the button listener when this object is destroyed
            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(HidePanel);
            }
        }
    }
}