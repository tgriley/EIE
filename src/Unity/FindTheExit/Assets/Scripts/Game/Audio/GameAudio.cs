using UnityEngine;

namespace FindTheExit.Game.Audio
{
    public sealed class GameAudio
    {
        private readonly AudioSource _source;
        private readonly AudioClip _click = SoundSynth.Click();
        private readonly AudioClip _ouch = SoundSynth.PlayerOuch();
        private readonly AudioClip _death = SoundSynth.PlayerDeath();
        private readonly AudioClip _pickup = SoundSynth.Pickup();
        private readonly AudioClip _win = SoundSynth.Win();
        private readonly AudioClip _shutter = SoundSynth.CameraShutter();

        public GameAudio(AudioSource source)
        {
            _source = source;
        }

        public void PlayClick() => _source.PlayOneShot(_click);
        public void PlayOuch() => _source.PlayOneShot(_ouch);
        public void PlayDeath() => _source.PlayOneShot(_death);
        public void PlayPickup() => _source.PlayOneShot(_pickup);
        public void PlayWin() => _source.PlayOneShot(_win);
        public void PlayShutter() => _source.PlayOneShot(_shutter);
    }
}
