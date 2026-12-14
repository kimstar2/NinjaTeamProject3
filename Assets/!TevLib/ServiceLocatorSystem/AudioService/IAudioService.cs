using _TevLib.SoundSystem;
using _TevLib.SoundSystem.Runtime;

namespace _TevLib.ServiceLocatorSystem.AudioService
{
    public enum SfxGroup
    {
        None = 0,
        EnemyHit = 1,
        EnemyLaunch = 2,
        EnemyWarning = 3,
        EnemyImpact = 4
    }

    public interface IAudioService
    {
        void PlaySfx(SoundClipSO clipData, int channel = 0, SfxGroup group = SfxGroup.None);
        void StopSfx(int channel = 0);
        
        void PlayBgm(SoundClipSO bgmSound);
        void StopBgm();
    }
}