using System.Collections.Generic;
using _TevLib.SoundSystem;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _TevLib.ServiceLocatorSystem.AudioService
{
    [DefaultExecutionOrder(-1000)]
    public class AudioService : MonoBehaviour , IAudioService
    {
        [SerializeField] private SoundPlayer soundPlayerPrefab;

        private Dictionary<int, SoundPlayer> _playerDict = new();

        private SoundPlayer _bgmPlayer;

        private sealed class VoiceLimit
        {
            private readonly double _interval;
            private readonly int _capacity;
            private readonly List<AudioSource> _voices;
            private double _nextStart;

            public VoiceLimit(double interval, int capacity)
            {
                _interval = interval;
                _capacity = capacity;
                _voices = new List<AudioSource>(capacity);
            }

            public bool CanPlay(double now)
            {
                if (now < _nextStart) return false;
                // The player lives longer than the clip. Only count audible voices.
                _voices.RemoveAll(source => source == null || !source.isPlaying);
                return _voices.Count < _capacity;
            }

            public void Register(AudioSource source, double now)
            {
                source.volume /= Mathf.Sqrt(1f + _voices.Count);
                _voices.Add(source);
                _nextStart = now + _interval;
            }
        }

        private readonly Dictionary<SfxGroup, VoiceLimit> _limits = new()
        {
            [SfxGroup.EnemyHit] = new VoiceLimit(0.045, 3),
            [SfxGroup.EnemyLaunch] = new VoiceLimit(0.055, 3),
            [SfxGroup.EnemyWarning] = new VoiceLimit(0.10, 2),
            [SfxGroup.EnemyImpact] = new VoiceLimit(0.05, 3)
        };

        private void Awake()
        {
            ServiceLocator.RegisterService<IAudioService>(this);
            _bgmPlayer = Instantiate(soundPlayerPrefab, transform);
        }

        private void Start()
        {
            _bgmPlayer.name = "BgmPlayer";
        }

        private void OnDestroy()
        {
            ServiceLocator.RegisterService<IAudioService>(new NullAudioService());
        }

        public void PlaySfx(SoundClipSO clipData, int channel = 0, SfxGroup group = SfxGroup.None)
        {
            double now = Time.unscaledTimeAsDouble;
            _limits.TryGetValue(group, out var limit);
            if (limit != null && !limit.CanPlay(now)) return;

            if (channel > 0)
                StopSfx(channel);

            SoundPlayer sfxPlayer = Instantiate(soundPlayerPrefab, transform);
            if (channel > 0)
                _playerDict[channel] = sfxPlayer;

            sfxPlayer.OnSoundFinished += HandleSoundFinish;
            sfxPlayer.PlaySound(clipData);
            limit?.Register(sfxPlayer.GetComponent<AudioSource>(), now);

            void HandleSoundFinish(SoundPlayer player)
            {
                player.OnSoundFinished -= HandleSoundFinish;
                if (channel > 0 && _playerDict.TryGetValue(channel, out SoundPlayer current) && current == player)
                    _playerDict.Remove(channel);

                Destroy(player.gameObject);
            }
        }

        public void StopSfx(int channel = 0)
        {
            if (_playerDict.Remove(channel, out SoundPlayer player) && player != null)
            {
                player.ForceSoundStop();
            }
        }

        public void PlayBgm(SoundClipSO bgmSound)
        {
            _bgmPlayer.ForceSoundStop();
            _bgmPlayer.PlaySound(bgmSound);
        }

        public void StopBgm()
        {
            _bgmPlayer.ForceSoundStop();
        }
    }
}
