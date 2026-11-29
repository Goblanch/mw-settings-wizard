using UnityEngine;

namespace MiradorWorks.Settings
{
    /// <summary>
    /// Numeric setting the game reads itself (e.g. mouse sensitivity, field of view).
    /// Range, step, default and display format are set in the inspector. Nothing is applied to the engine.
    /// </summary>
    [CreateAssetMenu(menuName = "Mirador Works/Settings/Game/Range", fileName = "GameRangeSetting")]
    public sealed class GameRangeSetting : RangeSetting
    {
        public GameRangeSetting() : base(min: 0f, max: 1f, step: 0.05f, defaultValue: 1f) { }

        public override void Apply(float value, SettingsApplyContext context) { }
    }
}