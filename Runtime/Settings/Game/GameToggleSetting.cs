using UnityEngine;

namespace MiradorWorks.Settings
{
    /// <summary>
    /// On/off toggle setting the game reads itself (e.g. invert Y). Nothing is applied to the engine.
    /// </summary>
    [CreateAssetMenu(menuName = "Mirador Works/Settings/Game/Toggle", fileName = "GameToggleSetting")]
    public sealed class GameToggleSetting : ToggleSetting
    {
        public override void Apply(bool value, SettingsApplyContext context) { }
    }
}