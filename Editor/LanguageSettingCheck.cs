using System.Collections.Generic;
using UnityEditor.Localization;
using UnityEngine.Localization.Settings;

namespace MiradorWorks.Settings.Editor
{
    /// <summary>
    /// The language setting needs Localization set up with at least two locales.
    /// </summary>
    internal sealed class LanguageSettingCheck : SettingsProfileCheck
    {
        public override void Collect(SettingsProfile profile, List<string> warnings)
        {
            LanguageSetting language = null;
            foreach (SettingDefinition setting in profile.Settings)
            {
                if (setting is LanguageSetting found)
                {
                    language = found;
                    break;
                }
            }

            if (language == null) return;

            if (!LocalizationSettings.HasSettings)
            {
                warnings.Add(
                    $"'{language.name}' needs Localization: Edit > Project Settings > Localization > Create, then add locales.");
                return;
            }

            int count = LocalizationEditorSettings.GetLocales().Count;
            if (count < 2)
                warnings.Add($"'{language.name}' has only {count} locale(s) to choose from. Add locales in the Localization Settings.");
        }
    }
}