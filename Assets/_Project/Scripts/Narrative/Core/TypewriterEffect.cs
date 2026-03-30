using System;
using System.Collections;
using UnityEngine;
using TMPro;

namespace DisOriented.Narrative.Core
{
    ///<summary>Typewriter text reveal for any TMP element</summary>

    public class TypewriterEffect : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float charactersPerSecond = 30f;
        [SerializeField] private float punctuationPause = 0.15f;

        private TextMeshProUGUI _textComponent;
        private Coroutine _revealCoroutine;
        private bool _isRevealing;
        private string _fullText;

        public bool IsRevealing => _isRevealing;

        ///<summary>Fires when all text has been revealed</summary>
        public event Action OnRevealComplete;

        public void Initialize(TextMeshProUGUI textComponent)
        {
            _textComponent = textComponent;
        }
        ///<summary>Start revealing text character by character</summary>
        public void Play(string text)
        {
            if (_textComponent == null) return;
            Stop();
            _fullText = text;
            _revealCoroutine = StartCoroutine(RevealCoroutine());
        }

        ///<summary>Skip to showing all text immediately</summary>
        public void SkipToEnd()
        {
            Stop();
            if (_textComponent != null && _fullText != null)
            {
                _textComponent.text = _fullText;
                _textComponent.maxVisibleCharacters = _fullText.Length;
            }
            OnRevealComplete?.Invoke();
        }

        ///<summary>Stop revealing</summary>
        public void Stop()
        {
            if (_revealCoroutine != null)
                StopCoroutine(_revealCoroutine);
            _isRevealing = false;
        }

        private IEnumerator RevealCoroutine()
        {
            _isRevealing = true;
            _textComponent.text = _fullText;
            _textComponent.maxVisibleCharacters = 0;

            float delay = 1f / charactersPerSecond;

            for (int i = 0; i < _fullText.Length; i++)
            {
                _textComponent.maxVisibleCharacters = i + 1;

                // Pause longer on punctuation
                char c = _fullText[i];
                if (c == '.' || c == '!' || c == '?' || c == ',')
                    yield return new WaitForSecondsRealtime(delay + punctuationPause);
                else 
                    yield return new WaitForSecondsRealtime(delay);
            }

            _isRevealing = false;
            OnRevealComplete?.Invoke();

        }

    }

}

