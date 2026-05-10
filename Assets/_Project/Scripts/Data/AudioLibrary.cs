using UnityEngine;

namespace SciFiDungeon.Core
{
    [CreateAssetMenu(fileName = "AudioLibrary", menuName = "Sci-Fi Dungeon/Audio Library")]
    public class AudioLibrary : ScriptableObject
    {
        [Header("Music")]
        [SerializeField] private AudioClip _menuMusic;
        [SerializeField] private AudioClip _defaultLevelMusic;

        [Header("Ambience")]
        [SerializeField] private AudioClip _defaultCaveAmbience;

        [Header("UI")]
        [SerializeField] private AudioClip[] _buttonClicks;
        [SerializeField] private AudioClip[] _buttonBacks;

        [Header("Game Events")]
        [SerializeField] private AudioClip[] _levelComplete;
        [SerializeField] private AudioClip[] _playerDeath;

        public AudioClip MenuMusic => _menuMusic;
        public AudioClip DefaultLevelMusic => _defaultLevelMusic;
        public AudioClip DefaultCaveAmbience => _defaultCaveAmbience;
        public AudioClip RandomButtonClick => PickRandom(_buttonClicks);
        public AudioClip RandomButtonBack => PickRandom(_buttonBacks);
        public AudioClip RandomLevelComplete => PickRandom(_levelComplete);
        public AudioClip RandomPlayerDeath => PickRandom(_playerDeath);

        public AudioClip PickRandom(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0)
            {
                return null;
            }

            return clips[Random.Range(0, clips.Length)];
        }
    }
}
