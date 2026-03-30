using UnityEngine;

namespace DisOriented.Narrative.Core
{
    public readonly struct DialogueLineEvent
    {
        public readonly DialogueNode Node;
        public readonly string SpeakerId;
        public readonly string Text; 
        public readonly string NodeType;

        public DialogueLineEvent(DialogueNode node)
        {
            Node = node;
            SpeakerId = node.speaker ?? "";
            Text = node.text ?? "";
            NodeType = node.type ?? "dialogue";
        }
    }
    public readonly struct DialogueChoiceEvent
    {
        public readonly DialogueNode Node;
        public readonly System.Collections.Generic.List<DialogueChoice> Choices;
        public readonly int MaxSelections;

        public DialogueChoiceEvent(DialogueNode node)
        {
            Node = node;
            Choices = node.choices; 
            MaxSelections = node.maxChoices;
        }
    }

    public readonly struct DialogueEndedEvent
    {
        public readonly string ConversationId;
        public readonly System.Collections.Generic.List<string> ChosenTags;

        public DialogueEndedEvent(string conversationId, System.Collections.Generic.List<string> chosenTags)
        {
            ConversationId = conversationId; 
            ChosenTags = chosenTags;
        }
    } 
}

