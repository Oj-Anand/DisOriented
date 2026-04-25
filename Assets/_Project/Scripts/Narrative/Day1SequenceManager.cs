using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DisOriented.Core;
using DisOriented.Data;
using DisOriented.Narrative.Core;

namespace DisOriented.Narrative
{
    /// <summary>
    /// Persistent singleton that orchestrates the Day 1 narrative experience.
    /// Lives on the [Managers] GameObject in the Boot scene so it survives
    /// scene transitions into minigames and back to the Room.
    ///
    /// Finds the Room scene's hotspots dynamically on each Room scene load.
    /// </summary>
    public class Day1SequenceManager : MonoBehaviour
    {
        // ─── Singleton ────────────────────────────────────────────────────────────
        public static Day1SequenceManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // ─── Inspector ────────────────────────────────────────────────────────────
        [Header("Debug")]
        [SerializeField] private bool _debugSkipMinigames;
        [Tooltip("If true, Begin() is called automatically when Day1Manager first initializes — useful for isolated testing.")]
        [SerializeField] private bool debugStartImmediately;

        [Header("Conversation Resource Paths")]
        [SerializeField] private string alarmConversationPath = "Dialogue/Day1/alarm_morning";
        [SerializeField] private string phoneReminderPath = "Dialogue/Day1/phone_reminder";
        [SerializeField] private string arrivedAtClassPath = "Dialogue/Day1/arrived_at_class";
        [SerializeField] private string walkingHomePath = "Dialogue/Day1/walking_home";
        [SerializeField] private string afternoonFreePath = "Dialogue/Day1/afternoon_free";
        [SerializeField] private string endingConversationPath = "Dialogue/Day1/ending";

        // ─── State ────────────────────────────────────────────────────────────────
        private bool _conversationDone;
        private MinigameResultData _lastResult;
        private bool _minigameReturned;
        private string _expectedMinigame;
        private bool _day1Running;

        // Hotspot refs — found dynamically when Room loads
        private HotspotInteractable _pacemogHotspot;
        private HotspotInteractable _jargonJamHotspot;
        private HotspotInteractable _socialHotspot;

        // ─────────────────────────────────────────────────────────────────────────
        //  UNITY
        // ─────────────────────────────────────────────────────────────────────────

        private void OnEnable()
        {
            RoomController.OnMinigameReturned += HandleMinigameReturned;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            RoomController.OnMinigameReturned -= HandleMinigameReturned;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start()
        {
            if (debugStartImmediately && !_day1Running)
            {
                // Try to bind hotspots if already in Room
                RefreshHotspotReferences();
                Begin();
            }
        }

        // ─────────────────────────────────────────────────────────────────────────
        //  SCENE HANDLING
        // ─────────────────────────────────────────────────────────────────────────

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "Room")
            {
                Debug.Log("[DAY1SEQ] Room scene loaded — refreshing hotspot references.");
                RefreshHotspotReferences();

                // Re-apply the current desired enabled state to whatever hotspot
                // the player is currently allowed to interact with — handled by
                // the coroutine's next SetHotspot() call in the wait loop.
            }
        }

        private void RefreshHotspotReferences()
        {
            _pacemogHotspot = null;
            _jargonJamHotspot = null;
            _socialHotspot = null;

            var allHotspots = FindObjectsByType<HotspotInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var h in allHotspots)
            {
                switch (h.TargetScene)
                {
                    case "Pacemog": _pacemogHotspot = h; break;
                    case "JargonJam": _jargonJamHotspot = h; break;
                    case "SocialCues": _socialHotspot = h; break;
                }
            }

            // Start all off — coroutine decides what to unlock
            SetHotspot(_pacemogHotspot, false);
            SetHotspot(_jargonJamHotspot, false);
            SetHotspot(_socialHotspot, false);

            Debug.Log($"[DAY1SEQ] Refreshed hotspots — Pacemog: {_pacemogHotspot != null}, JargonJam: {_jargonJamHotspot != null}, Social: {_socialHotspot != null}");
        }

        // ─────────────────────────────────────────────────────────────────────────
        //  PUBLIC API
        // ─────────────────────────────────────────────────────────────────────────

        /// <summary>Starts the Day 1 sequence. Called by ArrivalSequenceManager after sleep.</summary>
        public void Begin()
        {
            if (_day1Running)
            {
                Debug.LogWarning("[DAY1SEQ] Begin called but Day 1 is already running.");
                return;
            }

            Debug.Log("[DAY1SEQ] Begin() called — starting Day 1 sequence.");
            _day1Running = true;
            StartCoroutine(RunDay1());
        }

        // ─────────────────────────────────────────────────────────────────────────
        //  MAIN COROUTINE
        // ─────────────────────────────────────────────────────────────────────────

        private IEnumerator RunDay1()
        {
            // Make sure we have hotspot refs on the first tick
            if (_pacemogHotspot == null) RefreshHotspotReferences();

            // Step 1: alarm + morning narration
            yield return PlayConversation(alarmConversationPath);

            // Step 2: phone reminder to go to class
            yield return PlayConversation(phoneReminderPath);

            // Step 3: Unlock walk-to-class (Pacemog)
            SetHotspot(_pacemogHotspot, true);
            Debug.Log("[DAY1SEQ] Pacemog unlocked — waiting for player to walk to class.");
            yield return WaitForMinigame("Pacemog");
            MinigameResultData pacemogResult = _lastResult;

            // Step 4: Results + arrived-at-class monologue
            yield return ShowResultsScreen(pacemogResult);
            yield return PlayConversation(arrivedAtClassPath);

            // Step 5: Unlock JargonJam
            SetHotspot(_jargonJamHotspot, true);
            Debug.Log("[DAY1SEQ] JargonJam unlocked — waiting for player to go to class.");
            yield return WaitForMinigame("JargonJam");
            MinigameResultData jargonResult = _lastResult;

            // Step 6: Results
            yield return ShowResultsScreen(jargonResult);

            // Step 7: Walk home narration
            yield return PlayConversation(walkingHomePath);

            // Step 8: Second Pacemog (walk back to dorm)
            SetHotspot(_pacemogHotspot, true);
            Debug.Log("[DAY1SEQ] Pacemog re-unlocked — walking home.");
            yield return WaitForMinigame("Pacemog");
            MinigameResultData pacemogReturnResult = _lastResult;

            yield return ShowResultsScreen(pacemogReturnResult);

            // Lock Pacemog so player can't loop it
            SetHotspot(_pacemogHotspot, false);

            // Step 9: Unlock social — timing depends on Day 0 choice
            if (NarrativeFlags.RepliedToFriend)
            {
                Debug.Log("[DAY1SEQ] Friend hangout unlocked early (Day 0 reply).");
                SetHotspot(_socialHotspot, true);
            }
            else
            {
                yield return PlayConversation(afternoonFreePath);
                SetHotspot(_socialHotspot, true);
                Debug.Log("[DAY1SEQ] Social unlocked for evening.");
            }

            yield return WaitForMinigame("SocialCues");
            MinigameResultData socialResult = _lastResult;

            NarrativeFlags.SocialDay1Score = socialResult != null ? socialResult.ScorePercentage : 0f;

            // Step 10: Results + secret achievement check
            yield return ShowResultsScreen(socialResult);
            CheckSecretAchievement();

            // Step 11: Ending cinematic
            yield return PlayConversation(endingConversationPath);

            Debug.Log("[DAY1SEQ] Day 1 complete. Vertical slice finished.");
            _day1Running = false;

            // TODO: transition to credits or main menu
            // SceneTransitionManager.Instance.LoadScene("MainMenu", ...);
        }

        // ─────────────────────────────────────────────────────────────────────────
        //  HELPERS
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
                    Debug.LogError($"[DAY1SEQ] Conversation '{resourcePath}' timed out — JSON missing?");
                    break;
                }
                yield return null;
            }

            DialogueManager.Instance.OnConversationEnded -= HandleConversationEnded;
        }

        private void HandleConversationEnded(DialogueEndedEvent e) => _conversationDone = true;

        /// <summary>
        /// Wait until a minigame with the given name returns.
        /// </summary>
        private IEnumerator WaitForMinigame(string minigameName)
        {
            if (_debugSkipMinigames)
            {
                _lastResult = new MinigameResultData
                {
                    MinigameName = minigameName,
                    Succeeded = true,
                    ScorePercentage = 0.75f,
                };
                yield return new WaitForSeconds(0.5f);
                yield break;
            }

            _minigameReturned = false;
            _lastResult = null;
            _expectedMinigame = minigameName;

            yield return new WaitUntil(() => _minigameReturned);

            Debug.Log($"[DAY1SEQ] Returned from {minigameName}. Success: {_lastResult?.Succeeded}");
        }

        private void HandleMinigameReturned(MinigameResultData result)
        {
            if (result == null) return;
            if (_expectedMinigame == null)
            {
                Debug.Log($"[DAY1SEQ] Minigame return ignored (not waiting) — Name: '{result.MinigameName}'");
                return;
            }
            if (result.MinigameName != _expectedMinigame)
            {
                Debug.LogWarning($"[DAY1SEQ] Unexpected minigame return: got '{result.MinigameName}', expected '{_expectedMinigame}'");
                return;
            }

            _lastResult = result;
            _minigameReturned = true;
        }

        private IEnumerator ShowResultsScreen(MinigameResultData result)
        {
            if (result == null) yield break;
            Debug.Log($"[DAY1SEQ] Results — {result.MinigameName} | Success: {result.Succeeded} | Score: {result.ScorePercentage:P0}");
            yield return new WaitForSeconds(1.5f);
        }

        private void CheckSecretAchievement()
        {
            const float goodThreshold = 0.6f;

            bool day0Good = NarrativeFlags.PlayedSocialOnDay0 &&
                            NarrativeFlags.SocialDay0Score >= goodThreshold;
            bool day1Good = NarrativeFlags.SocialDay1Score >= goodThreshold;

            if (day0Good && day1Good)
            {
                NarrativeFlags.SecretAchievementUnlocked = true;
                Debug.Log("[DAY1SEQ] SECRET ACHIEVEMENT UNLOCKED: played social both days, scored Good+.");
            }
        }

        private void SetHotspot(HotspotInteractable hotspot, bool active)
        {
            if (hotspot == null)
            {
                Debug.LogWarning("[DAY1SEQ] SetHotspot called with null — hotspot not found in scene?");
                return;
            }
            Debug.Log($"[DAY1SEQ] SetHotspot: {hotspot.gameObject.name} → enabled={active}. (GameObject active: {hotspot.gameObject.activeInHierarchy})");
            hotspot.enabled = active;
        }
    }
}