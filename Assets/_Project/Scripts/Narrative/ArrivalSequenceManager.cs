using System.Collections;
using UnityEngine;
using DisOriented.Core;
using DisOriented.Data;
using DisOriented.Narrative.Core;

namespace DisOriented.Narrative
{
    public class ArrivalSequenceManager : MonoBehaviour
    {
        // ─── Singleton ────────────────────────────────────────────────────────────
        public static ArrivalSequenceManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // ─── Inspector ────────────────────────────────────────────────────────────
        [Header("Airport Video")]
        [SerializeField] private string airportVideoSceneName = "AirportVideo";

        [Header("Voiceover")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip voiceoverClip;

        [Header("Conversation Resource Paths")]
        [SerializeField] private string airportConversationPath  = "Dialogue/Day0/airport_arrival";
        [SerializeField] private string phoneConversationPath    = "Dialogue/Day0/phone_day0";
        [SerializeField] private string monologueConversationPath = "Dialogue/Day0/room_monologue";
        [SerializeField] private string sleepTransitionPath      = "Dialogue/Day0/day_transition";

        [Header("Scene Names")]
        [SerializeField] private string roomSceneName = "Room";

        // ─── State ────────────────────────────────────────────────────────────────
        private bool _conversationDone;
        private bool _sleepActivated;
        private bool _isRunning;
        private bool _day0SocialCompleted;   // NEW

        // ─────────────────────────────────────────────────────────────────────────

        public void BeginSequence()
        {
            if (_isRunning)
            {
                Debug.LogWarning("[ARRIVALSEQ] Already running.");
                return;
            }
            _isRunning = true;
            StartCoroutine(RunDay0());
        }

        public void OnSleepActivated() => _sleepActivated = true;

        // ─────────────────────────────────────────────────────────────────────────

        private IEnumerator RunDay0()
        {
            Debug.Log("[ARRIVALSEQ] Day 0 sequence started.");

            // Step 1: Airport video
            yield return PlayAirportVideo();

            // Step 2: Load Room
            bool roomReady = false;
            SceneTransitionManager.Instance.LoadScene(
                roomSceneName,
                onMidTransition: () => GameStateManager.Instance.TransitionTo(GameState.Room),
                onComplete: () => roomReady = true
            );
            yield return new WaitUntil(() => roomReady);

            Debug.Log("[ARRIVALSEQ] Room loaded. Starting phone messages.");

            // Step 3: Phone messages
            SetHotspotsEnabled(false);
            yield return PlayConversation(phoneConversationPath);

            NarrativeFlags.RepliedToFriend = DialogueManager.Instance.HasTag("replied_to_friend");
            Debug.Log($"[ARRIVALSEQ] RepliedToFriend: {NarrativeFlags.RepliedToFriend}");

            // Step 4: Room monologue
            yield return PlayConversation(monologueConversationPath);

            // Step 5: Enable sleep, and (if they replied to Addy) enable social as a bonus option
            EnableSleepHotspot();

            if (NarrativeFlags.RepliedToFriend)
            {
                EnableSocialHotspot();
                Debug.Log("[ARRIVALSEQ] Early social access unlocked (replied to Addy).");
            }

            Debug.Log("[ARRIVALSEQ] Waiting for player to sleep (or play social first)...");

            _sleepActivated = false;
            _day0SocialCompleted = false;

            // Listen for social minigame return while we're in Day 0
            RoomController.OnMinigameReturned += HandleDay0MinigameReturned;

            // Wait for sleep — player may freely play social first, which will put them back in Room
            yield return new WaitUntil(() => _sleepActivated);

            RoomController.OnMinigameReturned -= HandleDay0MinigameReturned;

            // Step 6: Sleep transition
            SetHotspotsEnabled(false);

            SceneTransitionManager.Instance.FadeAction(
                midAction: () =>
                {
                    TimeManager.Instance.AdvanceTime();
                    ResourceManager.Instance?.Modify(ResourceType.Energy, 60f);
                    Debug.Log("[ARRIVALSEQ] Time advanced. Day 1 begins.");
                }
            );

            yield return new WaitForSeconds(0.2f);
            yield return PlayConversation(sleepTransitionPath);

            // Step 7: Hand off to Day 1
            if (Day1SequenceManager.Instance != null)
                Day1SequenceManager.Instance.Begin();
            else
                Debug.LogError("[ARRIVALSEQ] Day1SequenceManager.Instance is null!");

            _isRunning = false;
            Debug.Log("[ARRIVALSEQ] Day 0 complete. Handed off to Day1SequenceManager.");
        }

        // ─────────────────────────────────────────────────────────────────────────
        //  Social minigame return handler
        // ─────────────────────────────────────────────────────────────────────────

        private void HandleDay0MinigameReturned(MinigameResultData result)
        {
            if (result == null) return;

            // During Day 0, the only minigame reachable is the social one.
            // Trust the event source rather than string-matching the minigame name.
            NarrativeFlags.PlayedSocialOnDay0 = true;
            NarrativeFlags.SocialDay0Score = result.ScorePercentage;
            _day0SocialCompleted = true;

            Debug.Log($"[ARRIVALSEQ] Day 0 social complete. Name: '{result.MinigameName}', Score: {result.ScorePercentage:P0}");

            EnableSleepHotspot();
            DisableSocialHotspot();
        }

        // ─────────────────────────────────────────────────────────────────────────
        //  Hotspot helpers
        // ─────────────────────────────────────────────────────────────────────────

        private IEnumerator PlayConversation(string resourcePath)
        {
            _conversationDone = false;
            DialogueManager.Instance.OnConversationEnded += HandleConversationEnded;
            DialogueManager.Instance.StartConversation(resourcePath);

            float timeout = 120f;
            float elapsed = 0f;
            while (!_conversationDone)
            {
                elapsed += Time.unscaledDeltaTime;
                if (elapsed > timeout)
                {
                    Debug.LogError($"[ARRIVALSEQ] Conversation '{resourcePath}' timed out — JSON missing?");
                    break;
                }
                yield return null;
            }

            DialogueManager.Instance.OnConversationEnded -= HandleConversationEnded;
        }

        private void HandleConversationEnded(DialogueEndedEvent e) => _conversationDone = true;

        private void SetHotspotsEnabled(bool enabled)
        {
            var hotspots = FindObjectsByType<HotspotInteractable>(FindObjectsSortMode.None);
            foreach (var h in hotspots)
                h.enabled = enabled;
        }

        private void EnableSleepHotspot()
        {
            var sleep = FindFirstObjectByType<SleepHotspot>(FindObjectsInactive.Include);
            if (sleep != null)
            {
                sleep.gameObject.SetActive(true);
                sleep.enabled = true;  
            } 
            else
                Debug.LogWarning("[ARRIVALSEQ] SleepHotspot not found in scene.");
        }

        // NEW: find the social hotspot by its target scene (or a tag, whichever you prefer)
        private void EnableSocialHotspot()
        {
            var socialHotspot = FindSocialHotspot();
            if (socialHotspot != null)
            {
                socialHotspot.enabled = true;
                Debug.Log($"[ARRIVALSEQ] Social hotspot enabled: {socialHotspot.gameObject.name} (component enabled: {socialHotspot.enabled})");
            }
            else
                Debug.LogWarning("[ARRIVALSEQ] Social hotspot not found in Room scene.");
        }

        private void DisableSocialHotspot()
        {
            var socialHotspot = FindSocialHotspot();
            if (socialHotspot != null)
                socialHotspot.enabled = false;
        }

        private HotspotInteractable FindSocialHotspot()
        {
            // Find the HotspotInteractable whose targetScene is the social minigame.
            // Adjust the string to match your actual SocialCues scene name.
            var allHotspots = FindObjectsByType<HotspotInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Debug.Log($"[ARRIVALSEQ] FindSocialHotspot: found {allHotspots.Length} total hotspots in scene.");

            foreach (var h in allHotspots)
            {
                Debug.Log($"[ARRIVALSEQ]   - {h.gameObject.name}: TargetScene='{h.TargetScene}'");

                if (h.TargetScene == "SocialCues")
                    return h;
            }
            return null;
        }

        private IEnumerator PlayAirportVideo()
        {
            bool videoSceneReady = false;
            bool videoCompleted = false;

            SceneTransitionManager.Instance.LoadScene(
                airportVideoSceneName,
                onComplete: () => videoSceneReady = true
            );
            yield return new WaitUntil(() => videoSceneReady);

            var player = FindFirstObjectByType<AirportVideoPlayer>();
            if (player == null)
            {
                Debug.LogError("[ARRIVALSEQ] AirportVideoPlayer not found in video scene!");
                yield break;
            }

            System.Action handler = () => videoCompleted = true;
            player.OnVideoComplete += handler;

            yield return new WaitUntil(() => videoCompleted);

            player.OnVideoComplete -= handler;
            Debug.Log("[ARRIVALSEQ] Airport video complete. Loading Room.");
        }
    }
}