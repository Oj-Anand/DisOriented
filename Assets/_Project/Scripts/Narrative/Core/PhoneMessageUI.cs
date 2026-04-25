using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using DisOriented.Narrative.Core;
using UnityEngine.InputSystem;

namespace DisOriented.Narrative
{
    /// <summary>
    /// Phone screen you can read and reply to messages on.
    /// Also renders multi-select choice buttons inline when a phone_message
    /// node has choices.
    /// </summary>
    public class PhoneMessageUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject phonePanel;
        [SerializeField] private Transform messageContainer;
        [SerializeField] private ScrollRect scrollRect;

        [Header("Prefabs")]
        [SerializeField] private GameObject receivedMessagePrefab;
        [SerializeField] private GameObject sentMessagePrefab;
        [Tooltip("Button-shaped bubble that renders a tappable reply option.")]
        [SerializeField] private GameObject replyChoicePrefab;

        [Header("Character Data")]
        [SerializeField] private CharacterDatabase characterDB;

        [Header("Animation")]
        [SerializeField] private float messageAppearDelay = 0.4f;

        private List<GameObject> _activeMessages = new List<GameObject>();
        private List<Button> _activeChoiceButtons = new List<Button>();
        private bool _waitingForTap;
        private int _choicesRemaining;
        private float _inputLockUntil = 0f;
        private bool _isPresenting = false;

        private void Awake()
        {
            phonePanel.SetActive(false);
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
            if (!_isPresenting) return; 
            if (!_waitingForTap) return;
            if (Time.unscaledTime < _inputLockUntil) return;   

            if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                _waitingForTap = false;
                DialogueManager.Instance?.AdvanceToNext();
            }
        }

        private void HandleLine(DialogueLineEvent e)
        {
            Debug.Log($"[PhoneMsg] HandleLine got type='{e.NodeType}', speaker='{e.SpeakerId}', text='{e.Text.Substring(0, Mathf.Min(30, e.Text.Length))}'");

            if (e.NodeType != "phone_message" && e.NodeType != "phone_reply")
            {
                
                _isPresenting = false;
                return;
            }
            
            _isPresenting = true;

            phonePanel.SetActive(true);

            bool isSent = (e.NodeType == "phone_reply");
            var prefab = isSent ? sentMessagePrefab : receivedMessagePrefab;

            var go = Instantiate(prefab, messageContainer);
            _activeMessages.Add(go);

            // Find the message text by path (must match prefab hierarchy)
            TextMeshProUGUI msgText = null;
            var bubbleBG = go.transform.Find("BubbleBG");
            if (bubbleBG != null)
                msgText = bubbleBG.Find("MessageText")?.GetComponent<TextMeshProUGUI>();
            if (msgText == null)
                Debug.LogWarning($"[PhoneMsg] Could not find BubbleBG/MessageText in prefab for '{e.SpeakerId}'");
            else
                msgText.text = e.Text;

            // Set sender name for received messages
            if (!isSent)
            {
                var nameLabel = go.transform.Find("SenderName")?.GetComponent<TextMeshProUGUI>();
                if (nameLabel != null)
                {
                    var character = characterDB?.GetCharacter(e.SpeakerId);
                    nameLabel.text = character != null ? character.displayName : e.SpeakerId;
                }
            }

            //Animate in
            var cg = go.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 0f;
                cg.DOFade(1f, 0.3f).SetDelay(messageAppearDelay);
                go.transform.DOScale(Vector3.one, 0.25f)
                    .From(Vector3.one * 0.8f)
                    .SetDelay(messageAppearDelay)
                    .SetEase(Ease.OutBack);
            }

            //Scroll to bottom
            Canvas.ForceUpdateCanvases();
            if (scrollRect != null)
                scrollRect.verticalNormalizedPosition = 0f;

            //Wait for tap to advance
            _waitingForTap = true;
            _inputLockUntil = Time.unscaledTime + 0.25f;   
        }

        /// <summary>
        /// Renders choice options as tappable reply bubbles inside the phone.
        /// Only handles phone-type choice nodes; ignores other dialogue choices.
        /// </summary>
        private void HandleChoice(DialogueChoiceEvent e)
        {
            if (e.Node.type != "phone_message" && e.Node.type != "phone_reply")
            {
                _isPresenting = false;
                return;

            }
            _isPresenting = true;

            Debug.Log($"[PhoneMsg] HandleChoice: {e.Choices.Count} options, pick {e.MaxSelections}");

            phonePanel.SetActive(true);
            _waitingForTap = false; // Don't auto-advance on click while choosing

            // Show the prompt text as a received-style bubble if there is one
            if (!string.IsNullOrEmpty(e.Node.text))
            {
                var promptGo = Instantiate(receivedMessagePrefab, messageContainer);
                _activeMessages.Add(promptGo);

                TextMeshProUGUI promptMsgText = null;
                var bubbleBG = promptGo.transform.Find("BubbleBG");
                if (bubbleBG != null)
                    promptMsgText = bubbleBG.Find("MessageText")?.GetComponent<TextMeshProUGUI>();
                if (promptMsgText != null) promptMsgText.text = e.Node.text;

                // Hide the sender name for the internal-thought prompt (it's Rahul talking to himself)
                var promptNameLabel = promptGo.transform.Find("SenderName")?.GetComponent<TextMeshProUGUI>();
                if (promptNameLabel != null) promptNameLabel.gameObject.SetActive(false);

                var cg = promptGo.GetComponent<CanvasGroup>();
                if (cg != null) cg.alpha = 1f;
            }

            _choicesRemaining = e.MaxSelections;

            // Spawn a choice button for each option
            for (int i = 0; i < e.Choices.Count; i++)
            {
                var choice = e.Choices[i];
                var btnGo = Instantiate(replyChoicePrefab, messageContainer);
                _activeMessages.Add(btnGo);

                var label = btnGo.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null) label.text = choice.text;

                var btn = btnGo.GetComponent<Button>();
                int index = i; // capture for closure
                btn.onClick.AddListener(() => HandleChoiceClicked(index, btn));
                _activeChoiceButtons.Add(btn);
            }

            //Scroll to bottom so the choices are visible
            Canvas.ForceUpdateCanvases();
            if (scrollRect != null)
                scrollRect.verticalNormalizedPosition = 0f;
        }

        private void HandleChoiceClicked(int index, Button clickedButton)
        {
            _choicesRemaining--;

            // Visually mark this one as selected
            clickedButton.interactable = false;
            var label = clickedButton.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.alpha = 0.4f;

            DialogueManager.Instance?.SubmitChoice(index);

            // If all selections are made, disable any remaining buttons
            if (_choicesRemaining <= 0)
            {
                foreach (var btn in _activeChoiceButtons)
                    if (btn != null) btn.interactable = false;
            }
        }

        private void HandleEnded(DialogueEndedEvent e)
        {
            _isPresenting = false;

            phonePanel.SetActive(false);
            foreach (var go in _activeMessages) Destroy(go);
            _activeMessages.Clear();
            _activeChoiceButtons.Clear();
        }
    }
}