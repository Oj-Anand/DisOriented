using UnityEngine;

namespace DisOriented.Minigames.JargonJam
{
    [CreateAssetMenu(fileName = "JargonJamConfig", menuName = "DisOriented/Minigames/Jargon Jam Config")]
    public class JargonJamConfig : ScriptableObject
    {
        [Header("Sentences")]
        public string[] jargonSentences = new string[]
        {
            "The epistemological framework necessitates a paradigm shift.",
            "Leveraging cross-platform synergies maximizes ROI.",
            "Deconstruct the normative heuristics of the syllabus.",
            "Synthesize the aggregate deliverables before the practicum.",
            "Quantitative ontologies preclude qualitative analysis."
        };
        public int sentencesToWin = 5;

        [Header("Rules & Timing")]
        public float startingTime = 20f;
        public float timeAddedPerSentence = 10f;
        public int allowedTyposPerSentence = 3;

        [Header("Feedback")]
        public float typoPauseDuration = 0.5f;

        [Header("Rewards & Penalties")]
        public float successMoodReward = 15f;
        public float successSwagReward = 20f;
        public float failEnergyPenalty = -10f;
        public float failMoodPenalty = -15f;
    }
}