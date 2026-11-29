namespace DialogueSystem
{
    /// <summary>Regla pura de si un trigger puede activarse (uso único + cooldown).</summary>
    public static class DialogueTriggerRules
    {
        /// <param name="playOnce">Si el trigger es de un solo uso.</param>
        /// <param name="consumed">Si ya se usó.</param>
        /// <param name="now">Tiempo actual (Time.time).</param>
        /// <param name="lastEndTime">Cuándo terminó la última activación; float.NegativeInfinity si nunca.</param>
        /// <param name="cooldown">Segundos de espera tras terminar.</param>
        public static bool CanActivate(bool playOnce, bool consumed, float now, float lastEndTime, float cooldown)
        {
            if (playOnce && consumed) return false;
            if (cooldown <= 0f) return true;
            return now >= lastEndTime + cooldown;
        }
    }
}
