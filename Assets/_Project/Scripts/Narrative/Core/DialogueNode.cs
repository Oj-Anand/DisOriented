using System;
using System.Collections.Generic;
using Unity.Collections;

namespace DisOriented.Narrative.Core
{
    /// <summary>
    /// A single node in a dialogue conversation 
    /// Deserializes directly from JSON
    /// </summary>
    public class DialogueNode
    {
        public string id;
        public string type;
        public string speaker; //Character id
        public string text; 
        public string next; //ID of next node, end is null

        //=========== CHOICE FIELDS =============
        public List<DialogueChoice> choices;
        public int maxChoices = 1; //how many can the player pick ? 

        //=========== CINEMATIC FIELDS ==========
        public string backgroundImage; //path

        //=========== METADATA ============
        public Dictionary<string, string> metadata; 

        public bool HasChoices => choices != null && choices.Count > 0;
        public bool IsEndNode => next == null && !HasChoices;
    }

    ///<summary>A single choice option within a diagloue node</summary>
    [Serializable]
    public class DialogueChoice
    {
        public string text; // Display text for this option
        public string nextId; // Node ID to jump to when selected
        public string tag; // tag for tracking
        public string condition; // condition to make this choice appear
    }
}


