using UnityEngine;

namespace SciFiDungeon.Core
{
    public class AudioManager : PersistentSingleton<AudioManager>
    {
        [SerializeField] private AudioLibrary _audioLibrary;

        [Header("Sources")]
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _ambienceSource;
        [SerializeField] private AudioSource _sfxSource;

        [Header("Volumes")]
        [Range(0f, 1f)]
        [SerializeField] private float _masterVolume = 1f;
        [Range(0f, 1f)]
        [SerializeField] private float _musicVolume = 0.8f;
        [Range(0f, 1f)]
        [SerializeField] private float _ambienceVolume = 0.7f;
        [Range(0f, 1f)]
        [SerializeField] private float _sfxVolume = 1f;

        protected override void OnAwake()
        {
            _musicSource = EnsureSource(_musicSource, "Music Source", true);
            _ambienceSource = EnsureSource(_ambienceSource, "Ambience Source", true);
            _sfxSource = EnsureSource(_sfxSource, "SFX Source", false);
            ApplyVolumes();
        }

        public void PlayMenuMusic()
        {
            PlayMusic(_audioLibrary != null ? _audioLibrary.MenuMusic : null);
            PlayAmbience(null);
        }

        public void PlayLevelAudio(LevelDefinition level)
        {
            AudioClip music = level != null ? level.Music : null;
            AudioClip ambience = level != null ? level.Ambience : null;

            if (music == null && _audioLibrary != null)
            {
                music = _audioLibrary.DefaultLevelMusic;
            }

            if (ambience == null && _audioLibrary != null)
            {
                ambience = _audioLibrary.DefaultCaveAmbience;
            }

            PlayMusic(music);
            PlayAmbience(ambience);
        }

        public void PlayButtonClick()
        {
            PlaySfx(_audioLibrary != null ? _audioLibrary.RandomButtonClick : null);
        }

        public void PlayButtonBack()
        {
            PlaySfx(_audioLibrary != null ? _audioLibrary.RandomButtonBack : null);
        }

        public void PlayLevelComplete()
        {
            PlaySfx(_audioLibrary != null ? _audioLibrary.RandomLevelComplete : null);
        }

        public void PlayPlayerDeath()
        {
            PlaySfx(_audioLibrary != null ? _audioLibrary.RandomPlayerDeath : null);
        }

        public void PlayMusic(AudioClip clip)
        {
            PlayLoopingSource(_musicSource, clip);
        }

        public void PlayAmbience(AudioClip clip)
        {
            PlayLoopingSource(_ambienceSource, clip);
        }

        public void PlaySfx(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null || _sfxSource == null)
            {
                return;
            }

            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
        }

        public void SetMasterVolume(float volume)
        {
            _masterVolume = Mathf.Clamp01(volume);
            ApplyVolumes();
        }

        public void SetMusicVolume(float volume)
        {
            _musicVolume = Mathf.Clamp01(volume);
            ApplyVolumes();
        }

        public void SetAmbienceVolume(float volume)
        {
            _ambienceVolume = Mathf.Clamp01(volume);
            ApplyVolumes();
        }

        public void SetSfxVolume(float volume)
        {
            _sfxVolume = Mathf.Clamp01(volume);
            ApplyVolumes();
        }

        private void PlayLoopingSource(AudioSource source, AudioClip clip)
        {
            if (source == null)
            {
                return;
            }

            if (clip == null)
            {
                source.Stop();
                source.clip = null;
                return;
            }

            if (source.clip == clip && source.isPlaying)
            {
                return;
            }

            source.clip = clip;
            source.Play();
        }

        private AudioSource EnsureSource(AudioSource source, string sourceName, bool loop)
        {
            if (source != null)
            {
                source.loop = loop;
                return source;
            }

            GameObject sourceObject = new GameObject(sourceName);
            sourceObject.transform.SetParent(transform);

            AudioSource createdSource = sourceObject.AddComponent<AudioSource>();
            createdSource.playOnAwake = false;
            createdSource.loop = loop;
            createdSource.spatialBlend = 0f;
            return createdSource;
        }

        private void ApplyVolumes()
        {
            if (_musicSource != null)
            {
                _musicSource.volume = _masterVolume * _musicVolume;
            }

            if (_ambienceSource != null)
            {
                _ambienceSource.volume = _masterVolume * _ambienceVolume;
            }

            if (_sfxSource != null)
            {
                _sfxSource.volume = _masterVolume * _sfxVolume;
            }
        }
    }
}
