using UnityEngine;

namespace DisOriented.Minigames.SocialCues
{
    [CreateAssetMenu(fileName = "ColourMixerConfig", menuName = "DisOriented/Colour Mixer Config")]
    public class ColourMixerConfig : ScriptableObject
    {
        [Header("Encounters")]
        public SocialEncounter[] encounters;

        [Header("Player Starting Palette")]
        [Tooltip("Rahul's identity colours before the gathering")]
        public Color[] startingPalette = new Color[]
        {
            new Color(1f, 0.6f, 0.2f),    // Warm orange
            new Color(0.9f, 0.75f, 0.3f),  // Gold
            new Color(0.85f, 0.4f, 0.15f), // amber
        };

        [Header("Comfort Meter")]
        [Tooltip("Seconds before comfort runs out per encounter")]
        public float comfortDuration = 20f;
        [Tooltip("If comfort hits 0, auto-submit current mix")]
        public bool autoSubmitOnTimeout = true;

        [Header("Colour Matching")]
        [Tooltip("Max RGB distance (sqrt(3) ~ 1.732 = max possible)")]
        public float perfectMatchThreshold = 0.15f;
        public float goodMatchThreshold = 0.4f;
        public float okMatchThreshold = 0.7f;

        [Header("Palette Blending")]
        [Tooltip("How much the player's guess blends into their palette (0-1)")]
        public float paletteBlendStrength = 0.3f;

        [Header("Scoring")]
        public int perfectMatchPoints = 100;
        public int goodMatchPoints = 70;
        public int okMatchPoints = 40;
        public int poorMatchPoints = 10;

        [Header("Resource Rewards")]
        public float baseMoodReward = 10f;
        [Tooltip("Extra Mood per 100 points scored")]
        public float moodPerHundredPoints = 3f;
        public float baseSwagReward = 5f;
        [Tooltip("Extra Swag per 100 points scored")]
        public float swagPerHundredPoints = 4f;

        [Header("Slider Defaults")]
        [Tooltip("Starting slider values for each encounter")]
        public float defaultR = 0.5f;
        public float defaultG = 0.5f;
        public float defaultB = 0.5f;

    }
}

