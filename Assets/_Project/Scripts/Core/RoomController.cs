using UnityEngine;
using TMPro;
using DisOriented.Core.Events;
using DisOriented.Data;
using DisOriented.UI;

namespace DisOriented.Core
{
    /// <summary>Manages camrra, hotspots, minigame returns and HUD visibility</summary>
    public class RoomController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RoomCameraController cameraController;
        [SerializeField] private ResourceHUD resourceHUD;
        [SerializeField] private TextMeshProUGUI returnInfoLabel;

        [Header("Hotspots")]
        [SerializeField] private HotspotInteractable[] hotspots;

        /// <summary>Static field used to pass minigame results across scenes.</summary>
        public static MinigameResultData LastMinigameResult { get; set; }

        /// <summary>
        /// Fires when the room processes a minigame return.
        /// Day1SequenceManager subscribes to this to receive results and drive narrative flow.
        /// </summary>
        public static event System.Action<MinigameResultData> OnMinigameReturned;

        void Start()
        {
            //HUD is visible in room
            if (resourceHUD != null)
                resourceHUD.ShowAll();

            //Check for minigame return
            HandleMinigameReturn();
        }

        private void HandleMinigameReturn()
        {
            var result = LastMinigameResult;
            if (result == null) return;

            // Notify sequence managers before clearing
            OnMinigameReturned?.Invoke(result);

            if (returnInfoLabel != null)
            {
                string outcome = result.Succeeded ? "Survived!" : "Wiped out!";
                returnInfoLabel.text =
                    $"{result.MinigameName}: {outcome}\n" +
                    $"Aura Points: {result.ScorePercentage * 1000:F0}\n" +
                    $"Cash: ${result.CashCollected:F0}";
                returnInfoLabel.gameObject.SetActive(true);
                StartCoroutine(HideReturnInfoAfterDelay(3f));

            }

            LastMinigameResult = null;
        }

        private System.Collections.IEnumerator HideReturnInfoAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (returnInfoLabel != null)
                returnInfoLabel.gameObject.SetActive(false);
        }

    }
}

