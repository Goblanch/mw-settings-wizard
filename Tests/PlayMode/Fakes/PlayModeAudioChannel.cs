using System.Collections.Generic;

namespace MiradorWorks.Settings.Tests.PlayMode
{
    /// <summary>Records the volumes it receives instead of touching the engine.</summary>
    public sealed class PlayModeAudioChannel : AudioChannel
    {
        public readonly List<float> Applied = new List<float>();

        protected override void ApplyVolume(float linear01) => Applied.Add(linear01);

        protected override void RestoreVolume() { }
    }
}