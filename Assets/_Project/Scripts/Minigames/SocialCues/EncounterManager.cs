using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DisOriented.Minigames.SocialCues
{
    public class EncounterManager : MonoBehaviour
    {
        [SerializeField] private ColourMixerConfig config;
        [SerializeField] private EncounterUI encounterUI;
        [SerializeField] private ColourSliderUI sliderUI;
        [SerializeField] private ComfortMeter comfortMeter;
        [SerializeField] private PaletteTracker paletteTracker;

        [Header("Timing")]
        [SerializeField] private float resultDisplayDuration = 2.5f;
        [SerializeField] private float betweenEncounterDelay = 1f;

        //=========== RESULTS ===========
        private int _currentIndex;
        private int _totalScore;
        private List<EncounterResult> _results = new List<EncounterResult>();
        private bool _isActive;

        public int TotalScore => _totalScore;
        public IReadOnlyList<EncounterResult> Results => _results;
        public bool IsComplete => _currentIndex >= config.encounters.Length;

        ///<summary>Fires when all encounters are done</summary>
        public event Action OnAllEncountersComplete;

        public void Initialize(ColourMixerConfig cfg)
        {
            config = cfg;
            _currentIndex = 0;
            _totalScore = 0;
            _results.Clear();
            _isActive = true;

            //Wire events
            sliderUI.OnColourSubmitted += HandleColourSubmitted;
            comfortMeter.OnComfortExpired += HandleComfortExpired;
        }

        ///<summary>Start the first encouter</summary>
        public void Begin()
        {
            StartEncounter(_currentIndex);
        }

        private void StartEncounter(int index)
        {
            if (index >= config.encounters.Length)
            {
                _isActive = false;
                OnAllEncountersComplete?.Invoke();
                return;
            }

            var encounter = config.encounters[index];
            encounterUI.ShowEncounter(encounter);
            sliderUI.Show(config.defaultR, config.defaultG, config.defaultB);
            comfortMeter.StartTimer(config.comfortDuration);
        }

        private void HandleColourSubmitted(Color guess)
        {
            ProcessGuess(guess);
        }

        private void HandleComfortExpired()
        {
            if (config.autoSubmitOnTimeout)
                sliderUI.ForceSubmit();
        }

        private void ProcessGuess(Color guess)
        {
            comfortMeter.StopTimer();
            sliderUI.Hide();

            var encounter = config.encounters[_currentIndex];
            float distance = ColourMixerUtils.ColourDistance(guess, encounter.targetColour);
            MatchQuality quality = ColourMixerUtils.GetMatchQuality(distance, config);
            int points = ColourMixerUtils.GetPoints(quality, config);
            _totalScore += points;

            //Get reaction line
            string reaction = quality switch
            {
                MatchQuality.Perfect => encounter.perfectReaction,
                MatchQuality.Good => encounter.goodReaction,
                MatchQuality.Ok => encounter.okReaction,
                _ => encounter.poorReaction,
            };

            //Record result
            _results.Add(new EncounterResult
            {
                CharacterName = encounter.characterName,
                PlayerGuess = guess,
                TargetColour = encounter.targetColour,
                Quality = quality,
                Points = points,
                Similarity = ColourMixerUtils.SimilarityScore(guess, encounter.targetColour),
            });

            //Blend guess into player palette (regardless of quality)
            paletteTracker.AbsorbColour(guess);

            //Show result
            encounterUI.ShowResult(guess, encounter.targetColour, quality, points, reaction);

            //Advance after delay
            StartCoroutine(AdvanceAfterDelay());
        }

        private IEnumerator AdvanceAfterDelay()
        {
            yield return new WaitForSeconds(resultDisplayDuration);
            encounterUI.Hide();
            yield return new WaitForSeconds(betweenEncounterDelay);

            _currentIndex++;
            StartEncounter(_currentIndex);
        }

        private void OnDestroy()
        {
            if (sliderUI != null)
                sliderUI.OnColourSubmitted -= HandleColourSubmitted;
            if (comfortMeter != null)
                comfortMeter.OnComfortExpired -= HandleComfortExpired;
        }

    }

    [Serializable]
    public class EncounterResult
    {
        public string CharacterName;
        public Color PlayerGuess;
        public Color TargetColour;
        public MatchQuality Quality;
        public int Points;
        public float Similarity; //0-1
    }

}

