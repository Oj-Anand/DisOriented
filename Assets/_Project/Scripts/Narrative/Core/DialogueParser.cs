using UnityEngine;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace DisOriented.Narrative.Core
{
    /// <summary>Loads and parses Json files</summary>
    public static class DialogueParser
    {
        public static Dictionary<string, DialogueConversation> _cache = 
            new Dictionary<string, DialogueConversation>();

        ///<summary>Loads a conversation from a TextAsset Json file which is cached by conversationId</summary>
        public static DialogueConversation Load(TextAsset jsonAsset)
        {
            if (jsonAsset == null)
            {
                Debug.LogError("[DialogueParser] Null TextAsset!");
                return null;
            }
            return ParseJson(jsonAsset.text); 
        }

        ///<summary>Load from a resource path</summary>
        public static DialogueConversation LoadFromResources(string path)
        {
            var asset = Resources.Load<TextAsset>(path);
            if (asset == null)
            {
                Debug.LogError($"[DialogueParser] Not found at Resources/{path}");
                return null;
            }
            return Load(asset);
        }

        ///<summary>Parse a raw JSON string</summary>
        public static DialogueConversation ParseJson(string json)
        {
            try
            {
                var conversation = JsonConvert.DeserializeObject<DialogueConversation>(
                    json, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                        MissingMemberHandling = MissingMemberHandling.Ignore
                    });
                if (conversation == null)
                {
                    Debug.LogError("[DialogueParser] Deserialization return null");
                    return null; 
                }

                conversation.BuildLookup();

                //Cache it 
                if (!string.IsNullOrEmpty(conversation.conversationId))
                    _cache[conversation.conversationId] = conversation;

                Debug.Log($"[DialogueParser] Loaded '{conversation.conversationId}' " +
                    $"with {conversation.nodes.Count} nodes.");
                return conversation;

            }
            catch (JsonException e)
            {
                Debug.LogError($"[DialogueParser] JSON parse error: {e.Message}");
                return null;
            }
        }

        ///<summary>Get a previously loaded conversation from cache</summary>
        public static DialogueConversation GetCached(string conversationId)
        {
            return _cache.TryGetValue(conversationId, out var c) ? c : null;
        }

        /// <summary> Clear the cache </summary>
        public static void ClearCache() => _cache.Clear();

    }
}

