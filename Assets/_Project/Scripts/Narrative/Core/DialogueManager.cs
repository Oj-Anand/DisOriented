using DisOriented.Narrative.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DisOriented.Narrative.Core
{
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public event Action<DialogueLineEvent> OnLinePresented;
        public event Action<DialogueChoiceEvent> OnChoicePresented;
        public event Action<DialogueEndedEvent> OnConversationEnded;

        private DialogueConversation _currentConversation;
        private DialogueNode _currentNode;
        private List<string> _chosenTags = new List<string>();
        private Queue<string> _pendingReplyQueue = new Queue<string>();  // CHANGED: was two Lists, now one Queue
        private int _remainingChoices;
        private bool _isActive;
        private bool _waitingForInput;

        public bool IsActive => _isActive;
        public bool IsWaitingForInput => _waitingForInput;
        public IReadOnlyList<string> ChosenTags => _chosenTags;

        public void StartConversation(DialogueConversation conversation)
        {
            if (conversation == null)
            {
                Debug.LogError("[DialogueMgr] Null conversation!");
                return;
            }

            _currentConversation = conversation;
            _chosenTags.Clear();
            _pendingReplyQueue.Clear();   // CHANGED: defensive clear
            _isActive = true;

            Debug.Log($"[DialogueMgr] Starting '{conversation.conversationId}'");
            PresentNode(conversation.GetFirstNode());
        }

        public void StartConversation(string resourcesPath)
        {
            var convo = DialogueParser.LoadFromResources(resourcesPath);
            if (convo != null) StartConversation(convo);
        }

        public void AdvanceToNext()
        {
            if (!_isActive || !_waitingForInput) return;
            if (_currentNode == null) return;

            if (_currentNode.HasChoices)
            {
                Debug.LogWarning("[DialogueMgr] Node has choices. Use SubmitChoice().");
                return;
            }

            if (_currentNode.IsEndNode)
            {
                // CHANGED: if we have more queued replies, play the next one before ending
                if (_pendingReplyQueue.Count > 0)
                {
                    var nextReplyId = _pendingReplyQueue.Dequeue();
                    var nextReply = _currentConversation.GetNode(nextReplyId);
                    if (nextReply != null)
                    {
                        PresentNode(nextReply);
                        return;
                    }
                }

                EndConversation();
                return;
            }

            var nextNode = _currentConversation.GetNode(_currentNode.next);
            if (nextNode == null)
            {
                Debug.LogError($"[DialogueMgr] Node '{_currentNode.next}' not found!");
                EndConversation();
                return;
            }

            PresentNode(nextNode);
        }

        public void SubmitChoice(int choiceIndex)
        {
            if (!_isActive || _currentNode == null) return;
            if (!_currentNode.HasChoices) return;
            if (choiceIndex < 0 || choiceIndex >= _currentNode.choices.Count) return;

            var choice = _currentNode.choices[choiceIndex];

            if (!string.IsNullOrEmpty(choice.tag))
            {
                _chosenTags.Add(choice.tag);
            }
            _pendingReplyQueue.Enqueue(choice.nextId);   // CHANGED: just enqueue

            _remainingChoices--;

            if (_remainingChoices <= 0)
            {
                ProcessMultiChoices();
            }
        }

        public bool HasTag(string tag)
        {
            return _chosenTags.Contains(tag);
        }

        private void PresentNode(DialogueNode node)
        {
            if (node == null) { EndConversation(); return; }

            _currentNode = node;
            _waitingForInput = true;

            if (node.HasChoices)
            {
                var available = new List<DialogueChoice>();
                foreach (var c in node.choices)
                {
                    if (string.IsNullOrEmpty(c.condition) || HasTag(c.condition))
                        available.Add(c);
                }
                node.choices = available;

                _remainingChoices = node.maxChoices;
                _pendingReplyQueue.Clear();   // CHANGED: single queue

                OnChoicePresented?.Invoke(new DialogueChoiceEvent(node));
            }
            else
            {
                OnLinePresented?.Invoke(new DialogueLineEvent(node));
            }
        }

        private void ProcessMultiChoices()
        {
            // CHANGED: dequeue the first reply to start, remaining stay in queue for AdvanceToNext to drain
            if (_pendingReplyQueue.Count > 0)
            {
                var firstReplyId = _pendingReplyQueue.Dequeue();
                var firstReply = _currentConversation.GetNode(firstReplyId);
                PresentNode(firstReply);
            }
            else
            {
                EndConversation();
            }
        }

        private void EndConversation()
        {
            _isActive = false;
            _waitingForInput = false;

            string id = _currentConversation?.conversationId ?? "unknown";
            Debug.Log($"[DialogueMgr] Conversation '{id}' ended. " +
                $"Tags: [{string.Join(", ", _chosenTags)}]");

            OnConversationEnded?.Invoke(new DialogueEndedEvent(id, new List<string>(_chosenTags)));

            _currentConversation = null;
            _currentNode = null;
            _pendingReplyQueue.Clear();   // CHANGED
        }
    }
}