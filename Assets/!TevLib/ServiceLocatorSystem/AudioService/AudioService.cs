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

        public void PlaySfx(SoundClipSO clipData, int channel = 0)
        {
            if (channel > 0)
                StopSfx(channel);

            SoundPlayer sfxPlayer = Instantiate(soundPlayerPrefab, transform);
            if (channel > 0)
                _playerDict[channel] = sfxPlayer;

            sfxPlayer.OnSoundFinished += HandleSoundFinish;
            sfxPlayer.PlaySound(clipData);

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
