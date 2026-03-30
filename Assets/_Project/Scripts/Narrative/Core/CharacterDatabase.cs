using UnityEngine;
using System;
using System.Collections.Generic;

namespace DisOriented.Narrative.Core
{ 
    /// <summary>
    /// Maps speaker ids to their characters voice and visuals
    /// </summary>
    [CreateAssetMenu(fileName = "CharacterDatabase", menuName = "DisOriented/CharacterDatabase")]
    public class CharacterDatabase : ScriptableObject
    {
        public CharacterData[] characters;

        [NonSerialized]
        private Dictionary<string, CharacterData> _lookup;

        ///<summary>Get character data by speaker ID</summary>
        public CharacterData GetCharacter(string speakerId)
        {
            if (_lookup == null) BuildLookup();
            if (string.IsNullOrEmpty(speakerId)) return null;
            return _lookup.TryGetValue(speakerId.ToLower(), out var data) ? data : null;
        }

        private void BuildLookup()
        {
            _lookup = new Dictionary<string, CharacterData>();
            if (characters == null) return;
            foreach (var c in characters)
            {
                if (!string.IsNullOrEmpty(c.speakerId))
                    _lookup[c.speakerId.ToLower()] = c;
            }
        }

        //Force rebuild on hot reload
        private void OnEnable() => _lookup = null;
    }

    [Serializable]
    public class CharacterData
    {
        [Tooltip("Must match speaker field in JSON exactly")]
        public string speakerId;
        public string displayName;
        public Sprite portrait;
        public Color textColor = Color.white;
        public Color nameColor = Color.white;

        [Header("Talking Sound (M4 Audio)")]
        [Tooltip("Pitch multiplier for gibberish talk sound")]
        public float voicePitch = 1f;
        [Tooltip("Speed of gibberish syllables")]
        public float voiceSpeed = 1f;
    }

}
