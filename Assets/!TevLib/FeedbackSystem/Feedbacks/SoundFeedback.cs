using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Utils;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;
using AudioType = _TevLib.SoundSystem.Runtime.AudioType;

namespace _TevLib.FeedbackSystem.Feedbacks
{
    public class SoundFeedback : AbstractFeedback
    {
        [SerializeField] private SoundClipSO[] soundClips;
        [SerializeField] private int channel = 0;
        [SerializeField] private SfxGroup group;
        private float _endTime;
        private SoundClipSO _curSoundClip;

        public override bool IsPlaying => Time.time < _endTime;

        public void PlaySound(SoundClipSO sound)
        {
            _curSoundClip = sound;
            if (_curSoundClip.audioType == AudioType.Sfx)
            {
                ServiceLocator.GetService<IAudioService>().PlaySfx(_curSoundClip, channel, group);
                _endTime =  Time.time + _curSoundClip.clip.length;
            }
            else if (_curSoundClip.audioType == AudioType.Bgm)
                ServiceLocator.GetService<IAudioService>().PlayBgm(_curSoundClip);
        }

        public override void PlayFeedback()
        {
            if (soundClips.TryGetRandom(out SoundClipSO clip))
                _curSoundClip = clip;
            else
                return;
            
            if (_curSoundClip == null)
            {
                Debug.LogWarning("[SoundFeedback] Sound clip is null");
                return;
            }

            if (_curSoundClip.audioType == AudioType.Sfx)
            {
                ServiceLocator.GetService<IAudioService>().PlaySfx(_curSoundClip, channel, group);
                _endTime =  Time.time + _curSoundClip.clip.length;
            }
            else if (_curSoundClip.audioType == AudioType.Bgm)
                ServiceLocator.GetService<IAudioService>().PlayBgm(_curSoundClip);
        }

        public override void StopFeedback()
        {
            if (_curSoundClip == null) return;
            if (_curSoundClip.audioType == AudioType.Sfx)
            {
                ServiceLocator.GetService<IAudioService>().StopSfx(channel);
                _endTime = 0;
            }
            else if (_curSoundClip.audioType == AudioType.Bgm)
                ServiceLocator.GetService<IAudioService>().StopBgm();
        }
    }
}