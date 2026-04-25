using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using DisOriented.Core;
using DisOriented.Data;
using DG.Tweening;

namespace DisOriented.Minigames.JargonJam
{
    public class JargonJamMinigame : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private JargonJamConfig config;
        [SerializeField] private JargonJamUI ui;

        [Header("Scenes")]
        [SerializeField] private string roomScene = "Room";

        [Header("Feedback Effects")]
        [SerializeField] private Transform laptopModelTransform;
        [SerializeField] private float shakeDuration = 0.2f;
        [SerializeField] private float shakeStrength = 0.1f;
        [SerializeField] private int shakeVibrato = 15; // How fast it vibrates

        private float _timeRemaining;
        private float _maxTime;
        private int _sentencesCompleted;
        private int _typosLeftThisSentence;

        private string _currentSentence;
        private int _currentTypingIndex;

        private bool _isPlaying;
        private bool _isPausedForTypo;

        private void Start()
        {
            ui.Initialize();
            StartGame();
        }

        private void StartGame()
        {
            _timeRemaining = config.startingTime;
            _maxTime = config.startingTime; // Used for UI fill percentage
            _sentencesCompleted = 0;

            LoadNextSentence();

            // Subscribe to raw text input from the New Input System
            Keyboard.current.onTextInput += OnTextInput;
            _isPlaying = true;
        }

        private void Update()
        {
            if (!_isPlaying) return;

            _timeRemaining -= Time.deltaTime;
            ui.UpdateTimerBar(_timeRemaining, _maxTime);

            if (_timeRemaining <= 0f)
            {
                EndGame(succeeded: false);
            }
        }

        private void LoadNextSentence()
        {
            _currentSentence = config.jargonSentences[Random.Range(0, config.jargonSentences.Length)];
            _currentTypingIndex = 0;
            _typosLeftThisSentence = config.allowedTyposPerSentence;

            ui.SetTargetSentence(_currentSentence);
            ui.UpdateTypoSlots(_typosLeftThisSentence);
        }

        private void OnTextInput(char inputChar)
        {
            if (!_isPlaying || _isPausedForTypo) return;

            // Ignore structural inputs like backspace or enter
            if (inputChar == '\b' || inputChar == '\n' || inputChar == '\r') return;

            char expectedChar = _currentSentence[_currentTypingIndex];

            if (inputChar == expectedChar)
            {
                _currentTypingIndex++;
                ui.UpdateTypedText(_currentSentence.Substring(0, _currentTypingIndex));

                if (_currentTypingIndex >= _currentSentence.Length)
                {
                    CompleteSentence();
                }
            }
            else
            {
                HandleTypo(inputChar);
            }
        }

        private void HandleTypo(char wrongChar)
        {
            _typosLeftThisSentence--;
            ui.UpdateTypoSlots(_typosLeftThisSentence);

            if (_typosLeftThisSentence <= 0)
            {
                EndGame(succeeded: false);
                return;
            }

            TriggerShake(); // Fire the DOTween shake!
            StartCoroutine(TypoFeedbackRoutine(wrongChar));
        }

        private void TriggerShake()
        {
            if (laptopModelTransform == null) return;

            // DOComplete() forces any currently running shake on this object to finish 
            // and snap back to its original position. This prevents the laptop from 
            // slowly drifting off the desk if the player spams wrong keys rapidly!
            laptopModelTransform.DOComplete();

            // Trigger the shake
            laptopModelTransform.DOShakePosition(shakeDuration, shakeStrength, shakeVibrato);
        }

        private IEnumerator TypoFeedbackRoutine(char wrongChar)
        {
            _isPausedForTypo = true;
            ui.ShowTypoFeedback(_currentSentence.Substring(0, _currentTypingIndex), wrongChar);

            yield return new WaitForSeconds(config.typoPauseDuration);

            _currentTypingIndex = 0;
            ui.UpdateTypedText("");
            _isPausedForTypo = false;
        }

        private void CompleteSentence()
        {
            _sentencesCompleted++;

            if (_sentencesCompleted >= config.sentencesToWin)
            {
                EndGame(succeeded: true);
            }
            else
            {
                _timeRemaining += config.timeAddedPerSentence;
                _maxTime = Mathf.Max(_maxTime, _timeRemaining); // Expand max time so UI bar doesn't overflow
                LoadNextSentence();
            }
        }

        private void EndGame(bool succeeded)
        {
            _isPlaying = false;
            Keyboard.current.onTextInput -= OnTextInput;

            var result = BuildResult(succeeded);
            result.ApplyRewards();

            RoomController.LastMinigameResult = result;
            Invoke(nameof(TransitionToResults), 1.5f);
        }

        private MinigameResultData BuildResult(bool succeeded)
        {
            var result = new MinigameResultData
            {
                MinigameName = "JargonJam",
                Succeeded = succeeded,
                ScorePercentage = (float)_sentencesCompleted / config.sentencesToWin,
                StarsEarned = succeeded ? 3 : 0
            };

            if (succeeded)
            {
                result.ResourceDeltas[ResourceType.Mood] = config.successMoodReward;
                result.ResourceDeltas[ResourceType.Swag] = config.successSwagReward;
            }
            else
            {
                result.ResourceDeltas[ResourceType.Energy] = config.failEnergyPenalty;
                result.ResourceDeltas[ResourceType.Mood] = config.failMoodPenalty;
            }

            return result;
        }

        private void TransitionToResults()
        {
            var gsm = GameStateManager.Instance;
            gsm.TransitionTo(GameState.MinigameResults);

            SceneTransitionManager.Instance.LoadScene(roomScene,
                onMidTransition: () =>
                {
                    gsm.TransitionTo(GameState.Room);
                }
            );
        }

        private void OnDestroy()
        {
            //nono memory leak
            if (Keyboard.current != null)
            {
                Keyboard.current.onTextInput -= OnTextInput;
            }
        }
    }
}