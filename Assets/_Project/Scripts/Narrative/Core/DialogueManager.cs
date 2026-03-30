using DisOriented.Narrative.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DisOriented.Narrative.Core
{
    ///<summary>Dialogue state machine for conversations</summary>
}
public class DialogueManager : MonoBehaviour
{
    //========== SINGLETON ===========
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

    //======== EVENTS ==========
    public event Action<DialogueLineEvent> OnLinePresented;
    public event Action<DialogueChoiceEvent> OnChoicePresented;
    public event Action<DialogueEndedEvent> OnConversationEnded;

    //========= STATE ==========
    private DialogueConversation _currentConversation;
    private DialogueNode _currentNode;
    private List<string> _chosenTags = new List<string>();
    private List<string> _pendingMultiChoiceTags = new List<string>();
    private List<string> _pendingMultiChoiceNextIds = new List<string>();
    private int _remainingChoices;
    private bool _isActive;
    private bool _waitingForInput;

    public bool IsActive => _isActive;
    public bool IsWaitingForInput => _waitingForInput;
    public IReadOnlyList<string> ChosenTags => _chosenTags;

    //=============== PUBLIC API =================
    /// <summary>Start a conversation from a loaded conversation object.</summary>
    public void StartConversation(DialogueConversation conversation)
    {
        if (conversation == null)
        {
            Debug.LogError("[DialogueMgr] Null conversation!");
            return;
        }

        _currentConversation = conversation;
        _chosenTags.Clear();
        _isActive = true;

        Debug.Log($"[DialogueMgr] Starting '{conversation.conversationId}'");
        PresentNode(conversation.GetFirstNode());
    }

    /// <summary>Start a conversation by loading from Resources path.</summary>
    public void StartConversation(string resourcesPath)
    {
        var convo = DialogueParser.LoadFromResources(resourcesPath);
        if (convo != null) StartConversation(convo);
    }

    ///<summary>Advance to the next node</summary>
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

    ///<summary>
    ///Submit a choice selection
    ///Advances immediate for single choice
    ///waits untill choices accumilate for multiple choice
    ///</summary>
    public void SubmitChoice(int choiceIndex)
    {
        if (!_isActive || _currentNode == null) return;
        if (!_currentNode.HasChoices) return;
        if (choiceIndex < 0 || choiceIndex >= _currentNode.choices.Count) return;

        var choice = _currentNode.choices[choiceIndex];

        // Record tag if present
        if (!string.IsNullOrEmpty(choice.tag))
        {
            _chosenTags.Add(choice.tag);
            _pendingMultiChoiceTags.Add(choice.tag);
        }
        _pendingMultiChoiceNextIds.Add(choice.nextId);

        _remainingChoices--;

        if (_remainingChoices <= 0)
        {
            // All choices made, now process them in order
            ProcessMultiChoices();
        }
    }

    /// <summary>Check if a tag has been chosen in this conversation.</summary>
    public bool HasTag(string tag)
    {
        return _chosenTags.Contains(tag);
    }


    ///============ INTERNAL ==============
    private void PresentNode(DialogueNode node)
    {
        if (node == null) { EndConversation(); return; }

        _currentNode = node;
        _waitingForInput = true;

        if (node.HasChoices)
        {
            // Filter choices by condition tags
            var available = new List<DialogueChoice>();
            foreach (var c in node.choices)
            {
                if (string.IsNullOrEmpty(c.condition) || HasTag(c.condition))
                    available.Add(c);
            }
            node.choices = available;

            _remainingChoices = node.maxChoices;
            _pendingMultiChoiceTags.Clear();
            _pendingMultiChoiceNextIds.Clear();

            OnChoicePresented?.Invoke(new DialogueChoiceEvent(node));
        }
        else
        {
            OnLinePresented?.Invoke(new DialogueLineEvent(node));
        }
    }
    private void ProcessMultiChoices()
    {
        // For multi-choice: play through each chosen reply in sequence,
        // then advance to the last choice's nextId (or a shared continue node)
        // For simplicity, jump to the first reply node and chain from there
        if (_pendingMultiChoiceNextIds.Count > 0)
        {
            // Navigate to first chosen reply
            var firstNext = _currentConversation.GetNode(_pendingMultiChoiceNextIds[0]);
            PresentNode(firstNext);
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
    }

}
