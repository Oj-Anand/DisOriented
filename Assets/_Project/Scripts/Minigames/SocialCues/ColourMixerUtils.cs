using UnityEngine;

namespace DisOriented.Minigames.SocialCues
{
    /// <summary>
    /// Colour math utils for the social cues minigame
    /// </summary>
    public static class ColourMixerUtils
    {
        ///<summary>
        ///Euclidian distance b/w 2 colours in rgb space
        /// 0 = identical , ~2 = as far apart as possible
        /// </summary>
        public static float ColourDistance(Color a, Color b)
        {
            float dr = a.r - b.r;
            float dg = a.g - b.g;
            float db = a.b - b.b;
            return Mathf.Sqrt(dr * dr + dg * dg + db * db);
        }

        ///<summary>Normalize the similarity scope </summary>
        public static float SimilarityScore(Color guess, Color target)
        {
            float maxDist = Mathf.Sqrt(3f); // ~1.732
            float dist = ColourDistance(guess, target);
            return 1f - Mathf.Clamp01(dist / maxDist);
        }

        ///<summary>use the distance to get a match tier</summary>
        public static MatchQuality GetMatchQuality(float distance, ColourMixerConfig config)
        {
            if (distance <= config.perfectMatchThreshold)
                return MatchQuality.Perfect;
            if (distance <= config.goodMatchThreshold)
                return MatchQuality.Good;
            if (distance <= config.okMatchThreshold)
                return MatchQuality.Ok;
            return MatchQuality.Poor;
        }

        ///<summary>Get points based on match tieer</summary>
        public static int GetPoints(MatchQuality quality, ColourMixerConfig config)
        {
            return quality switch
            {
                MatchQuality.Perfect => config.perfectMatchPoints,
                MatchQuality.Good => config.goodMatchPoints,
                MatchQuality.Ok => config.okMatchPoints,
                MatchQuality.Poor => config.poorMatchPoints,
                _ => 0,
            };
        }

        ///<summary>Blend a new color into an existing pallete</summary>
        public static Color[] BlendIntoPalette(Color[] currentPalette, Color newColour, float blendStrength)
        {
            Color[] result = new Color[currentPalette.Length];
            for (int i = 0; i < currentPalette.Length; i++)
            {
                result[i] = Color.Lerp(currentPalette[i], newColour, blendStrength);
            }
            return result;
        }

    }

    public enum MatchQuality
    {
        Perfect,
        Good,
        Ok,
        Poor
    }

}

