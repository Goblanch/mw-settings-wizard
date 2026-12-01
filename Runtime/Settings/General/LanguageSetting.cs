using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace MiradorWorks.Settings
{
    /// <summary>
    /// Game language: one option per locale in the Localization Settings. The key is the locale code ("es", "en-GB").
    /// By default, the locale closest to the system language. Labels are each language in itself ("Español").
    /// </summary>
    [CreateAssetMenu(menuName = "Mirador Works/Settings/General/Language", fileName = "LanguageSetting")]
    public sealed class LanguageSetting : ChoiceSetting
    {
        [NonSerialized] List<ChoiceOption> cachedOptions;

        public override IReadOnlyList<ChoiceOption> GetOptions(SettingsContext context)
        {
            if (cachedOptions != null && cachedOptions.Count > 0)
                return cachedOptions;

            var options = new List<ChoiceOption>();
            if (IsLocalizationReady())
            {
                foreach (Locale locale in LocalizationSettings.AvailableLocales.Locales)
                {
                    if (locale == null) continue;

                    string code = locale.Identifier.Code;
                    options.Add(ChoiceOption.Text(code, LanguageNames.Label(code, locale.LocaleName)));
                }
            }

            cachedOptions = options;
            return cachedOptions;
        }

        public override string GetDefault(SettingsContext context)
        {
            IReadOnlyList<ChoiceOption> options = GetOptions(context);

            if (IndexOf(options, DefaultKey) >= 0)
                return DefaultKey;

            string system = new LocaleIdentifier(Application.systemLanguage).Code;
            return LanguageNames.Closest(system, options) ?? base.GetDefault(context);
        }

        protected override string FindClosest(string key, IReadOnlyList<ChoiceOption> options) =>
            LanguageNames.Closest(key, options);

        public override void Apply(string value, SettingsApplyContext context)
        {
            if (!IsLocalizationReady())
                return;

            Locale locale = LocalizationSettings.AvailableLocales.GetLocale(new LocaleIdentifier(value));
            if (locale != null && LocalizationSettings.SelectedLocale != locale)
                LocalizationSettings.SelectedLocale = locale;
        }

        // Localization loads its locales asynchronously; the settings service is synchronous.
        // If it has not finished, wait for it here (fine on PC, risk R10). To avoid the wait,
        // await LocalizationSettings.InitializationOperation before SettingsService.Initialize().
        static bool IsLocalizationReady()
        {
            if (!LocalizationSettings.HasSettings)
                return false;

            AsyncOperationHandle<LocalizationSettings> operation = LocalizationSettings.InitializationOperation;
            if (!operation.IsDone)
                operation.WaitForCompletion();

            return operation.Status == AsyncOperationStatus.Succeeded;
        }
    }
}