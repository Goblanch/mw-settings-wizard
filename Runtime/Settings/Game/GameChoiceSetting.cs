using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace MiradorWorks.Settings
{
    /// <summary>
    /// Setting with a fixed list of options defined in the inspector (e.g. difficulty).
    /// The option key is what gets saved: do not change keys after release, labels can change.
    /// Nothing is applied to the engine.
    /// </summary>
    [CreateAssetMenu(menuName = "Mirador Works/Settings/Game/Choice", fileName = "GameChoiceSetting")]
    public sealed class GameChoiceSetting : ChoiceSetting
    {
        [Serializable]
        public sealed class Option
        {
            [SerializeField] string key;
            [SerializeField] LocalizedString label = new LocalizedString();

            public Option(string key, LocalizedString label)
            {
                this.key = key;
                this.label = label;
            }

            public string Key => key;
            public LocalizedString Label => label;
        }

        [SerializeField] List<Option> options = new List<Option>();
        [NonSerialized] List<ChoiceOption> cachedOptions; // built once, reused.

        public IReadOnlyList<Option> Options => options;

        public override IReadOnlyList<ChoiceOption> GetOptions(SettingsContext context)
        {
            if (cachedOptions == null)
            {
                cachedOptions = new List<ChoiceOption>(options.Count);
                foreach (Option option in options)
                    cachedOptions.Add(ChoiceOption.Localized(option.Key, option.Label));
            }

            return cachedOptions;
        }

        // Unity calls this when the asset is edited in the inspector.
        // The cache would still have old options, so drop it: the next GetOptions rebuilds it.
        internal void OnValidate() => cachedOptions = null;

        public override void Apply(string value, SettingsApplyContext context) { }
    }
}