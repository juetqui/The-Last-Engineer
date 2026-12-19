namespace DialogueSystem
{
    /// <summary>Pure rules for the death dialogues: when a death speaks and which line of the list comes next.</summary>
    public static class DeathDialogueRules
    {
        public const int NoIndex = -1;

        /// <param name="deathCount">Deaths by this cause, this one included (1 = first).</param>
        /// <param name="everyNDeaths">Speaks on deaths N, 2N, 3N... Values below 1 count as 1 (every death).</param>
        /// <param name="speakOnFirstDeath">Also speaks on the first death, even if N is greater than 1.</param>
        public static bool ShouldSpeak(int deathCount, int everyNDeaths, bool speakOnFirstDeath)
        {
            if (deathCount <= 0) return false;
            if (speakOnFirstDeath && deathCount == 1) return true;

            int interval = everyNDeaths < 1 ? 1 : everyNDeaths;
            return deathCount % interval == 0;
        }

        /// <summary>Next index in order, wrapping to the start. <see cref="NoIndex"/> if the list is empty.</summary>
        /// <param name="previousIndex">Index played last time, or <see cref="NoIndex"/> if none yet.</param>
        public static int NextInOrder(int previousIndex, int count)
        {
            if (count <= 0) return NoIndex;
            if (previousIndex < 0) return 0;
            return (previousIndex + 1) % count;
        }

        /// <summary>
        /// Random index that never repeats the previous one when the list has more than one entry.
        /// </summary>
        /// <param name="randomValue">Value in [0, 1), e.g. UnityEngine.Random.value.</param>
        public static int NextRandom(int previousIndex, int count, float randomValue)
        {
            if (count <= 0) return NoIndex;
            if (count == 1) return 0;

            bool hasPrevious = previousIndex >= 0 && previousIndex < count;
            int choices = hasPrevious ? count - 1 : count;
            int pick = (int)(Clamp01Exclusive(randomValue) * choices);

            // Skips over the previous index so it is never picked twice in a row.
            if (hasPrevious && pick >= previousIndex) pick++;
            return pick;
        }

        private const float JustBelowOne = 0.9999999f;

        private static float Clamp01Exclusive(float value)
        {
            if (value < 0f) return 0f;
            return value > JustBelowOne ? JustBelowOne : value;
        }
    }
}
