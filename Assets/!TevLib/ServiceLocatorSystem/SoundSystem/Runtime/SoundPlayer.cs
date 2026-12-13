using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

namespace _TevLib.SoundSystem.Runtime
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundPlayer : MonoBehaviour
    {
        [SerializeField] private AudioMixerGroup sfxMixerGroup;
        [SerializeField] private AudioMixerGroup bgmMixerGroup;

        private AudioSource _audioSource;
        private Coroutine _finishTimer;
        private bool _playbackActive;

        public event Action<SoundPlayer> OnSoundFinished;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        public void PlaySound(SoundClipSO clipData)
        {
            CancelFinishTimer();
            if (clipData.audioType == AudioType.Sfx)
                _audioSource.outputAudioMixerGroup = sfxMixerGroup;
            else if (clipData.audioType == AudioType.Bgm)
                _audioSource.outputAudioMixerGroup = bgmMixerGroup;
            
            _audioSource.volume = clipData.volume;
            _audioSource.pitch = clipData.pitch;
            
            if (clipData.randomizePitch)
                _audioSource.pitch += Random.Range(-clipData.randomPitchModifier, clipData.randomPitchModifier);
            
            _audioSource.clip = clipData.clip;
            _audioSource.loop = clipData.isLoop;
            
            float startTime = clipData.startTime;
            float endTime = clipData.endTime;

            _audioSource.timeSamples = Mathf.RoundToInt(startTime * clipData.clip.frequency); // frequency = 주파수
            _audioSource.Play();
            _playbackActive = true;

            if (!clipData.isLoop)
            {
                float duration = (endTime - startTime) / Mathf.Abs(_audioSource.pitch);
                _finishTimer = StartCoroutine(FinishAfter(duration + 0.2f));
            }
        }

        private IEnumerator FinishAfter(float duration)
        {
            yield return new WaitForSeconds(duration);
            _finishTimer = null;
            ForceSoundStop();
        }

        private void CancelFinishTimer()
        {
            if (_finishTimer == null)
                return;

            StopCoroutine(_finishTimer);
            _finishTimer = null;
        }

        public void ForceSoundStop()
        {
            if (!_playbackActive)
                return;

            _playbackActive = false;
            CancelFinishTimer();
            _audioSource.Stop();
            OnSoundFinished?.Invoke(this);
        }
    }
}
