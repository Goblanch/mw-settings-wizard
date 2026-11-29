using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MiradorWorks.Settings.Tests.PlayMode
{
    /// <summary>Risk R9: channels are applied again on the next frame so the AudioMixer keeps startup values.</summary>
    public sealed class AudioChannelStatesTests
    {
        PlayModeAudioChannel channel;
        AudioChannelStates states;

        [SetUp]
        public void SetUp()
        {
            channel = ScriptableObject.CreateInstance<PlayModeAudioChannel>();
            states = new AudioChannelStates();
        }

        [TearDown]
        public void TearDown()
        {
            states?.Dispose();
            Object.Destroy(channel);
        }

        [UnityTest]
        public IEnumerator FirstUse_IsAppliedAgainOnTheNextFrame()
        {
            states.SetVolume(channel, 0.3f);
            Assert.That(channel.Applied.Count, Is.EqualTo(1));

            yield return null;
            yield return null;

            Assert.That(channel.Applied.Count, Is.EqualTo(2));
            Assert.That(channel.Applied[1], Is.EqualTo(0.3f).Within(0.0001f));
        }

        [UnityTest]
        public IEnumerator ReapplyHappensOnlyOnce()
        {
            states.SetVolume(channel, 0.3f);
            yield return null;
            yield return null;

            states.SetVolume(channel, 0.6f);
            yield return null;
            yield return null;

            Assert.That(channel.Applied, Is.EqualTo(new[] { 0.3f, 0.3f, 0.6f }).Within(0.0001f));
        }

        [UnityTest]
        public IEnumerator DisposedBeforeTheNextFrame_DoesNotReapply()
        {
            states.SetVolume(channel, 0.3f);
            states.Dispose();
            states = null;

            yield return null;
            yield return null;

            Assert.That(channel.Applied.Count, Is.EqualTo(1));
        }
    }
}