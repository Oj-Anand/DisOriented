using System;
using UnityEngine;

namespace DisOriented.Minigames.SocialCues
{
    /// <summary>
    /// One person at the gathering 
    /// Defines their color, hint and dialogue
    /// </summary>
    [Serializable]
    public class SocialEncounter
    {
        [Header("Character")]
        public string characterName;
        public string characterId;   // Maps to CharacterDb
        public Sprite portrait;       

        [Header("Their Colour")]
        [Tooltip("The colour swatch shown next to their portrait")]
        public Color personalColour;

        [Header("The Hint")]
        [TextArea(2, 4)]
        public string hintDialogue;

        [Header("Target Colour")]
        [Tooltip("The colour the player is trying to match")]
        public Color targetColour;

        [Header("Reactions")]
        [TextArea(1, 2)]
        public string perfectReaction;   // "Yooo you GET it!"
        [TextArea(1, 2)]
        public string goodReaction;      // "Haha yeah kinda!"
        [TextArea(1, 2)]
        public string okReaction;        // "Uhh... sure I guess?"
        [TextArea(1, 2)]
        public string poorReaction;      // "...nah you buggin"

    }
}

