using System;
using System.Collections.Generic;
using System.Globalization;

namespace MiradorWorks.Settings
{
    /// <summary>
    /// Pure language logic of LanguageSetting: labels and closest-code matching
    /// </summary>
    internal static class LanguageNames
    {
        static readonly char[] Separators = { '-', '_' };

        /// <summary>
        /// The language name in that language, capitalized ("Español"), or the fallback.
        /// </summary>
        public static string Label(string code, string fallback)
        {
            // An empty code would return the invariant culture ("Invariant Language (Invariant Country)").
            if (string.IsNullOrEmpty(code))
                return string.IsNullOrEmpty(fallback) ? string.Empty : fallback;

            try
            {
                string native = CultureInfo.GetCultureInfo(code).NativeName;
                if (!string.IsNullOrEmpty(native))
                    return char.ToUpper(native[0], CultureInfo.InvariantCulture) + native.Substring(1);
            }
            catch (ArgumentException)
            {
                // Unknown or malformed code (CultureNotFoundException derives from ArgumentException).
            }

            return string.IsNullOrEmpty(fallback) ? code : fallback;
        }

        /// <summary>
        /// The option with the same code (ignoring case), else one with the same language ("es-MX" -> "es-ES"), else null.
        /// </summary>
        public static string Closest(string code, IReadOnlyList<ChoiceOption> options)
        {
            if (string.IsNullOrEmpty(code) || options == null)
                return null;

            foreach (ChoiceOption option in options)
            {
                if (string.Equals(option.Key, code, StringComparison.OrdinalIgnoreCase))
                    return option.Key;
            }

            string language = LanguageOf(code);
            foreach (ChoiceOption option in options)
            {
                if (option.Key != null && string.Equals(LanguageOf(option.Key), language, StringComparison.OrdinalIgnoreCase))
                    return option.Key;
            }

            return null;
        }

        // "es-ES" -> "es"
        static string LanguageOf(string code)
        {
            int separator = code.IndexOfAny(Separators);
            return separator < 0 ? code : code.Substring(0, separator);
        }
    }
}