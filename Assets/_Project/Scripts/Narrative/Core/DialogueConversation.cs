using System;
using System.Collections.Generic;
using UnityEngine;

namespace DisOriented.Narrative.Core
{
    /// <summary>
    /// A complete conversation loaded from JSON
    /// </summary>
    public class DialogueConversation
    {
        public string conversationId; 
        public List<DialogueNode> nodes;

        //========= RUNTIME LOOKUP ===========
        [NonSerialized]
        private Dictionary<string, DialogueNode> _nodeLookup;

        ///<summary>Build the ID-to-node lookup</summary>
        public void BuildLookup()
        {
            _nodeLookup = new Dictionary<string, DialogueNode>();
            foreach (var node in nodes)
            {
                if (string.IsNullOrEmpty(node.id))
                {
                    Debug.LogWarning($"[Dialogue] Node with empty ID in '{conversationId}'");
                    continue; 
                }
                if (!_nodeLookup.TryAdd(node.id, node))
                {
                    Debug.LogError($"[Dialogue] Duplicate node ID '{node.id}' in '{conversationId}'"); 
                }
            }
        }

        ///<summary>Get a node by its unique id</summary>
        public DialogueNode GetNode(string id)
        {
            if(_nodeLookup == null) BuildLookup();
            return _nodeLookup.TryGetValue(id, out var node) ? node : null; 
        }

        ///<summary>Get the first node in conversation</summary>
        public DialogueNode GetFirstNode()
        {
            return  nodes != null && nodes.Count > 0 ? nodes[0] : null;
        }

    }

}
