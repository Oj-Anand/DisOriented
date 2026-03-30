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
    /// Phone screen you can read and reply to messages on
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

        [Header("Character Data")]
        [SerializeField] private CharacterDatabase characterDB;

        [Header("Animation")]
        [SerializeField] private float messageAppearDelay = 0.4f;

        private List<GameObject> _activeMessages = new List<GameObject>();
        private bool _waitingForTap;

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
            if (!_waitingForTap) return;
            if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                _waitingForTap = false;
                DialogueManager.Instance?.AdvanceToNext();
            }
        }

        private void HandleLine(DialogueLineEvent e)
        {
            if (e.NodeType != "phone_message" && e.NodeType != "phone_reply")
                return;

            phonePanel.SetActive(true);

            bool isSent = (e.NodeType == "phone_reply");
            var prefab = isSent ? sentMessagePrefab : receivedMessagePrefab;

            var go = Instantiate(prefab, messageContainer);
            _activeMessages.Add(go);

            //Set message text
            var msgText = go.GetComponentInChildren<TextMeshProUGUI>();
            if (msgText != null) msgText.text = e.Text;

            //Set sender name for received messages
            if (!isSent)
            {
                var character = characterDB.GetCharacter(e.SpeakerId);
                var nameLabel = go.transform.Find("SenderName")
                    ?.GetComponent<TextMeshProUGUI>();
                if (nameLabel != null && character != null)
                    nameLabel.text = character.displayName;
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
        }

        private void HandleEnded(DialogueEndedEvent e)
        {
            phonePanel.SetActive(false);
            foreach (var go in _activeMessages) Destroy(go);
            _activeMessages.Clear();
        }

    }
}

