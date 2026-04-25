namespace DisOriented.Core
{
    /// <summary>
    /// Static cross-scene flags set by narrative choices and read by sequence managers.
    /// Reset on New Game via NarrativeFlags.Reset().
    /// </summary>
    public static class NarrativeFlags
    {
        /// <summary>True if the player replied to their friend's message on Day 0.</summary>
        public static bool RepliedToFriend { get; set; }

        /// <summary>True if the social minigame was played on Day 0 (early unlock).</summary>
        public static bool PlayedSocialOnDay0 { get; set; }

        /// <summary>Score percentage (0–1) from the Day 0 social minigame, if played.</summary>
        public static float SocialDay0Score { get; set; }

        /// <summary>Score percentage (0–1) from the Day 1 social minigame.</summary>
        public static float SocialDay1Score { get; set; }

        /// <summary>True if the secret achievement has been unlocked.</summary>
        public static bool SecretAchievementUnlocked { get; set; }

        public static void Reset()
        {
            RepliedToFriend        = false;
            PlayedSocialOnDay0     = false;
            SocialDay0Score        = 0f;
            SocialDay1Score        = 0f;
            SecretAchievementUnlocked = false;
        }
    }
}
