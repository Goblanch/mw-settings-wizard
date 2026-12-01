using System;
using System.Collections.Generic;

namespace MiradorWorks.Settings.Editor
{
    internal sealed class GameChoiceKeysCheck : SettingsProfileCheck
    {
        public override void Collect(SettingsProfile profile, List<string> warnings)
        {
            foreach (SettingDefinition setting in profile.Settings)
            {
                if (!(setting is GameChoiceSetting choice)) continue;

                if (choice.Options.Count == 0)
                {
                    warnings.Add($"'{setting.name}' has no options: it is hidden from the menu.");
                    continue;
                }

                var keys = new HashSet<string>(StringComparer.Ordinal);
                var reported = new HashSet<string>(StringComparer.Ordinal);

                foreach (GameChoiceSetting.Option option in choice.Options)
                {
                    if (string.IsNullOrEmpty(option.Key))
                    {
                        warnings.Add($"'{setting.name}' has an option with an empty key: it cannot be saved.");
                        continue;
                    }

                    if (!keys.Add(option.Key))
                    {
                        if (reported.Add(option.Key))
                            warnings.Add($"'{setting.name}' has the key '{option.Key}' more than once: only the first one can be selected.");
                        continue;
                    }

                    if (!SettingId.IsValid(option.Key))
                    {
                        warnings.Add(
                            $"'{setting.name}' has the key '{option.Key}' with an invalid format. " +
                            "Use 1–64 letters, digits, '.', '_' or '-'.");
                    }
                }
            }
        }
    }
}