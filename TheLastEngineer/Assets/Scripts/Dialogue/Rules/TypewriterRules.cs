using System;
using UnityEngine;

namespace DialogueSystem
{
    /// <summary>Pausa extra que se agrega después de cualquiera de los caracteres indicados.</summary>
    [Serializable]
    public struct PunctuationPause
    {
        [Tooltip("Caracteres que disparan la pausa, todos juntos. Ej: \".!?\"")]
        public string Characters;

        [Tooltip("Segundos extra de espera después del carácter.")]
        [Min(0f)] public float ExtraSeconds;

        public PunctuationPause(string characters, float extraSeconds)
        {
            Characters = characters;
            ExtraSeconds = extraSeconds;
        }
    }

    /// <summary>Reglas puras del efecto máquina de escribir (timing y sonido).</summary>
    public static class TypewriterRules
    {
        /// <summary>Velocidad mínima para evitar divisiones por cero o esperas infinitas.</summary>
        public const float MinCharactersPerSecond = 1f;

        /// <summary>Segundos entre caracteres; usa la velocidad de la línea si es mayor a 0.</summary>
        public static float SecondsPerCharacter(float lineCharactersPerSecond, float defaultCharactersPerSecond)
        {
            float cps = lineCharactersPerSecond > 0f ? lineCharactersPerSecond : defaultCharactersPerSecond;
            return 1f / Mathf.Max(MinCharactersPerSecond, cps);
        }

        /// <summary>
        /// Pausa extra tras <paramref name="current"/>. Con <paramref name="onlyBeforeWhitespace"/> la pausa
        /// solo se aplica si lo que sigue es un espacio, salto de línea o el final del texto, así
        /// "3.14", "..." o "¿¡" no frenan en el medio.
        /// </summary>
        public static float GetExtraPause(char current, bool nextIsWhitespaceOrEnd, PunctuationPause[] pauses, bool onlyBeforeWhitespace)
        {
            if (pauses == null) return 0f;
            if (onlyBeforeWhitespace && !nextIsWhitespaceOrEnd) return 0f;

            for (int i = 0; i < pauses.Length; i++)
            {
                string characters = pauses[i].Characters;
                if (!string.IsNullOrEmpty(characters) && characters.IndexOf(current) >= 0)
                    return Mathf.Max(0f, pauses[i].ExtraSeconds);
            }
            return 0f;
        }

        /// <summary>Espacios, tabs y saltos de línea no suenan ni cuentan para el intervalo de sonido.</summary>
        public static bool IsSilent(char c) => char.IsWhiteSpace(c) || char.IsControl(c);
    }
}
