using System.Collections;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _Members.KDH.Scripts.System
{
    public class PlayRandomSound : MonoBehaviour
    {
        [SerializeField] private SoundClipSO[] bgm;

        private int _lastIndex = -1;
        private Coroutine _playRoutine;

        private void Start()
        {
            PlayRandom();
        }

        private void OnDestroy()
        {
            StopRandom();
        }

        public void PlayRandom()
        {
            if (bgm == null || bgm.Length == 0) return;

            if (_playRoutine != null)
                StopCoroutine(_playRoutine);

            _playRoutine = StartCoroutine(PlayLoop());
        }

        public void StopRandom()
        {
            if (_playRoutine != null)
                StopCoroutine(_playRoutine);

            _playRoutine = null;
            ServiceLocator.GetService<IAudioService>().StopBgm();
        }

        private IEnumerator PlayLoop()
        {
            while (true)
            {
                SoundClipSO next = GetNextClip();
                ServiceLocator.GetService<IAudioService>().PlayBgm(next);

                yield return new WaitForSecondsRealtime(GetDuration(next));
            }
        }

        private SoundClipSO GetNextClip()
        {
            int index = Random.Range(0, bgm.Length);

            if (bgm.Length > 1 && index == _lastIndex)
                index = (index + Random.Range(1, bgm.Length)) % bgm.Length;

            _lastIndex = index;
            return bgm[index];
        }

        private float GetDuration(SoundClipSO data)
        {
            float end = data.endTime > data.startTime ? data.endTime : data.clip.length;
            return (end - data.startTime) / data.pitch;
        }
    }
}