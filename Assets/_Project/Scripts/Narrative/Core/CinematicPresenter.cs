using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using DisOriented.Narrative.Core;
using Unity.AI.Navigation;
using UnityEngine.InputSystem;

namespace DisOriented.Narrative
{
    /// <summary>
    /// Handles narrative moments reequiring full screen cinmeatics, with narration
    /// </summary>
    public class CinematicPresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject cinematicPanel;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI narrationText;
        [SerializeField] private TypewriterEffect typewriter;
        [SerializeField] private GameObject continuePrompt;

        [Header("Background Image Lookup")]
        [SerializeField] private CinematicBackground[] backgrounds;

        private bool _textRevealed;

        private void Awake()
        {
            cinematicPanel.SetActive(false);
            typewriter.Initialize(narrationText);
            typewriter.OnRevealComplete += () =>
            {
                _textRevealed = true;
                if (continuePrompt != null) continuePrompt.SetActive(true);
            };
        }

        private void OnEnable()
        {
            var dm = DialogueManager.Instance;
            if (dm != null)
            {
                dm.OnLinePresented += HandleLine;
                dm.OnConversationEnded += HandleEnded;
            }
        }

        private void OnDisable()
        {
            var dm = DialogueManager.Instance;
            if (dm != null)
            {
                dm.OnLinePresented -= HandleLine;
                dm.OnConversationEnded -= HandleEnded;
            }
        }
        private void Update()
        {
            if (!cinematicPanel.activeSelf) return;
            if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (typewriter.IsRevealing)
                    typewriter.SkipToEnd();
                else if (_textRevealed)
                    DialogueManager.Instance?.AdvanceToNext();
            }
        }
        private void HandleLine(DialogueLineEvent e)
        {
            if (e.NodeType != "cinematic") return;

            cinematicPanel.SetActive(true);

            //Set background image from key
            string bgKey = e.Node.backgroundImage;
            if (!string.IsNullOrEmpty(bgKey))
            {
                var bg = System.Array.Find(backgrounds, b => b.key == bgKey);
                if (bg != null && backgroundImage != null)
                {
                    backgroundImage.sprite = bg.sprite;
                    backgroundImage.DOFade(1f, 0.5f).From(0f);
                }
            }

            _textRevealed = false;
            if (continuePrompt != null) continuePrompt.SetActive(false);
            typewriter.Play(e.Text);
        }

        private void HandleEnded(DialogueEndedEvent e)
        {
            cinematicPanel.SetActive(false);
        }

        [System.Serializable]
        public class CinematicBackground
        {
            public string key;        //Matches backgroundImage in JSON
            public Sprite sprite;
        }

    }
}

