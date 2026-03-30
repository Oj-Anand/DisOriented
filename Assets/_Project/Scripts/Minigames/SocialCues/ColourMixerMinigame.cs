using UnityEngine;
using DisOriented.Core;
using DisOriented.Data;

namespace DisOriented.Minigames.SocialCues
{
    public class ColourMixerMinigame : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private ColourMixerConfig config;

        [Header("Systems")]
        [SerializeField] private EncounterManager encounterManager;
        [SerializeField] private PaletteTracker paletteTracker;
        [SerializeField] private PaletteResultsScreen resultsScreen;

        [Header("Scenes")]
        [SerializeField] private string roomScene = "Room";

        private void Start()
        {
            //Initialize systems
            paletteTracker.Initialize(
                config.startingPalette, config.paletteBlendStrength);
            encounterManager.Initialize(config);

            //Wire completion
            encounterManager.OnAllEncountersComplete += HandleAllComplete;
            resultsScreen.OnContinuePressed += HandleResultsContinue;

            //Start the encounters
            encounterManager.Begin();
        }

        private void HandleAllComplete()
        {
            //Show palette results
            resultsScreen.Show(paletteTracker,encounterManager.TotalScore,config.encounters.Length);
        }

        private void HandleResultsContinue()
        {
            resultsScreen.Hide();

            //Build result data
            var result = BuildResult();
            result.ApplyRewards();
            TimeManager.Instance?.AdvanceTime();
            RoomController.LastMinigameResult = result;

            //Transition back to room
            var gsm = GameStateManager.Instance;
            gsm.TransitionTo(GameState.MinigameResults);
            SceneTransitionManager.Instance.LoadScene(roomScene,
                onMidTransition: () => gsm.TransitionTo(GameState.Room));
        }
        private MinigameResultData BuildResult()
        {
            int score = encounterManager.TotalScore;
            float avgSimilarity = 0f;
            foreach (var r in encounterManager.Results)
                avgSimilarity += r.Similarity;
            avgSimilarity /= encounterManager.Results.Count;

            var result = new MinigameResultData
            {
                MinigameName = "Colour Mixer",
                Succeeded = true, //no fail state
                ScorePercentage = avgSimilarity,
                StarsEarned = score >= 300 ? 3 : score >= 200 ? 2 : score >= 100 ? 1 : 0,
            };

            float moodReward = config.baseMoodReward + (score / 100f) * config.moodPerHundredPoints;
            float swagReward = config.baseSwagReward + (score / 100f) * config.swagPerHundredPoints;

            result.ResourceDeltas[ResourceType.Mood] = moodReward;
            result.ResourceDeltas[ResourceType.Swag] = swagReward;

            return result;
        }

        private void OnDestroy()
        {
            if (encounterManager != null)
                encounterManager.OnAllEncountersComplete -= HandleAllComplete;
            if (resultsScreen != null)
                resultsScreen.OnContinuePressed -= HandleResultsContinue;
        }

    }
}

