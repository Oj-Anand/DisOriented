using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using DisOriented.Narrative.Core;
using UnityEngine.InputSystem;

namespace DisOriented.Narrative
{
    ///<summary>Renders dialgue with portraits, tyepwriter animation for text, and choices</summary>
    public class DialogueUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private Image portraitImage;
        [SerializeField] private TextMeshProUGUI nameLabel;
        [SerializeField] private TextMeshProUGUI dialogueText;
        [SerializeField] private GameObject continuePrompt;
        [SerializeField] private TypewriterEffect typewriter;
        [SerializeField] private ChoicePresenter choicePresenter;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Character Data")]
        [SerializeField] private CharacterDatabase characterDB;

        [Header("Animation")]
        [SerializeField] private float fadeInDuration = 0.3f;

        private bool _textFullyRevealed;
        private float _inputLockUntil = 0f;
        private bool _isPresenting = false;  
        private void Awake()
        {
            dialoguePanel.SetActive(false);
            choicePresenter.Hide();
            typewriter.Initialize(dialogueText);
            typewriter.OnRevealComplete += () => {
                _textFullyRevealed = true;
                if (continuePrompt != null) continuePrompt.SetActive(true);
            };
            choicePresenter.OnChoiceSelected += HandleChoiceSelected;
        }

        private void OnEnable()
        {
            var dm = DialogueManager.Instance;
            if (dm != null)
            {
                dm.OnLinePresented += HandleLine;
                dm.OnChoicePresented += HandleChoice;
                dm.OnConversationEnded += HandleEnded;
            }
        }

        private void OnDisable()
        {
            var dm = DialogueManager.Instance;
            if (dm != null)
            {
                dm.OnLinePresented -= HandleLine;
                dm.OnChoicePresented -= HandleChoice;
                dm.OnConversationEnded -= HandleEnded;
            }
        }
        private void Update()
        {
            //Click or Space to advance - also skips the animation
            if (!DialogueManager.Instance?.IsActive ?? true) return;
            if(!_isPresenting) return; 
            if (Time.unscaledTime < _inputLockUntil) return;

            if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Debug.Log($"[DialogueUI] Input detected. typewriter.IsRevealing={typewriter.IsRevealing}, _textFullyRevealed={_textFullyRevealed}, _inputLockUntil={_inputLockUntil}, Time.unscaledTime={Time.unscaledTime}");

                if (typewriter.IsRevealing)
                {
                    typewriter.SkipToEnd();
                }
                else if (_textFullyRevealed)
                {
                    DialogueManager.Instance.AdvanceToNext();
                }
            }
        }

        //============= EVENT HANDLES ===============
        private void HandleLine(DialogueLineEvent e)
        {
            
            Debug.Log($"[DialogueUI] HandleLine: type='{e.NodeType}', textFullyRevealed before reset={_textFullyRevealed}, text='{e.Text.Substring(0, Mathf.Min(30, e.Text.Length))}'");

            //Route different node types to different presenters
            if (e.NodeType == "cinematic")
            {
                //Cinematic nodes handled by CinematicPresenter
                return;
            }
            if (e.NodeType == "phone_message" || e.NodeType == "phone_reply")
            {
                //Phone nodes handled by PhoneMessageUI
                _isPresenting = false;
                return;
            }

            _isPresenting = true;
            ShowDialoguePanel();
            choicePresenter.Hide();

            //Set character info
            var character = characterDB.GetCharacter(e.SpeakerId);
            if (character != null)
            {
                nameLabel.text = character.displayName;
                nameLabel.color = character.nameColor;
                portraitImage.sprite = character.portrait;
                portraitImage.enabled = character.portrait != null;
                dialogueText.color = character.textColor;
            }
            else if (e.NodeType == "narration" || e.NodeType == "transition")
            {
                nameLabel.text = "";
                portraitImage.enabled = false;
                dialogueText.color = Color.white;
                dialogueText.fontStyle = FontStyles.Italic;

            }

            //Start typewriter
            _textFullyRevealed = false;
            _inputLockUntil = Time.unscaledTime + 0.25f;
            if (continuePrompt != null) continuePrompt.SetActive(false);
            typewriter.Play(e.Text);
        }
        private void HandleChoice(DialogueChoiceEvent e)
        {
            // Phone-type choices are handled by PhoneMessageUI, not here
            if (e.Node.type == "phone_message" || e.Node.type == "phone_reply")
            {
                _isPresenting = false;
                return;
            }
            

            _isPresenting = true;
            ShowDialoguePanel();

            //Show the choice prompt text
            if (!string.IsNullOrEmpty(e.Node.text))
            {
                _textFullyRevealed = false;
                if (continuePrompt != null) continuePrompt.SetActive(false);
                typewriter.Play(e.Node.text);
            }

            choicePresenter.ShowChoices(e);
        }

        private void HandleChoiceSelected(int index)
        {
            DialogueManager.Instance?.SubmitChoice(index);
        }

        private void HandleEnded(DialogueEndedEvent e)
        {
            _isPresenting = false;
            HideDialoguePanel();
        }

        //========= SHOW / HIDE ==========
        private void ShowDialoguePanel()
        {
            dialoguePanel.SetActive(true);
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.DOFade(1f, fadeInDuration).SetUpdate(true);
            }
        }

        private void HideDialoguePanel()
        {
            if (canvasGroup != null)
            {
                canvasGroup.DOFade(0f, fadeInDuration).SetUpdate(true)
                    .OnComplete(() => dialoguePanel.SetActive(false));
            }
            else
            {
                dialoguePanel.SetActive(false);
            }
            choicePresenter.Hide();
        }

    }
}

