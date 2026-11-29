using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace MiradorWorks.Settings
{
    /// <summary>
    /// Volume and mute of every channel, shared by all audio settings of one settings service.
    /// It lives in the service (GetOrAddService), not in the channel asset, so nothing survives between
    /// Play sessions when Domain Reload is disabled. Disposed with the service: channels are restored.
    /// </summary>
    internal sealed class AudioChannelStates : IDisposable
    {
        struct State
        {
            public float Volume;
            public bool Muted;
        }

        readonly Dictionary<AudioChannel, State> states = new Dictionary<AudioChannel, State>();
        readonly CancellationTokenSource disposed = new CancellationTokenSource();
        bool reapplyScheduled;

        public static AudioChannelStates Get(SettingsContext context) =>
            context.GetOrAddService(() => new AudioChannelStates());

        public void SetVolume(AudioChannel channel, float volume)
        {
            State state = GetState(channel);
            state.Volume = volume;
            Store(channel, state);
        }

        public void SetMuted(AudioChannel channel, bool muted)
        {
            State state = GetState(channel);
            state.Muted = muted;
            Store(channel, state);
        }

        State GetState(AudioChannel channel) =>
            states.TryGetValue(channel, out State state) ? state : new State { Volume = 1f };

        void Store(AudioChannel channel, State state)
        {
            // State is a struct: GetState returned a copy, so it has to be written back.
            states[channel] = state;
            Push(channel, state);
            ScheduleReapply();
        }

        static void Push(AudioChannel channel, State state) => channel.Apply(state.Muted ? 0f : state.Volume);

        // Risk R9: an AudioMixer ignores SetFloat calls made before it has finished initializing
        // (e.g. in the Awake of the first scene). Applying every channel again on the next frame makes
        // the startup values stick. Once per service is enough: later changes happen long after startup.
        void ScheduleReapply()
        {
            if (reapplyScheduled || !Application.isPlaying)
                return;

            reapplyScheduled = true;
            ReapplyNextFrameAsync(disposed.Token);
        }

        async void ReapplyNextFrameAsync(CancellationToken token)
        {
            try
            {
                await Awaitable.NextFrameAsync(token);
            }
            catch (OperationCanceledException)
            {
                return; // The service was disposed before the next frame
            }

            foreach (KeyValuePair<AudioChannel, State> pair in states)
            {
                if (pair.Key != null)
                    Push(pair.Key, pair.Value);
            }
        }

        public void Dispose()
        {
            foreach (AudioChannel channel in states.Keys)
            {
                if (channel != null)
                    channel.Restore();
            }

            states.Clear();
        }
    }
}