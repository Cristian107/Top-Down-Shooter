using UnityEngine;

namespace SciFiDungeon.Core
{
    [CreateAssetMenu(fileName = "LevelDefinition", menuName = "Sci-Fi Dungeon/Level Definition")]
    public class LevelDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string _id = "level_01";
        [SerializeField] private string _displayName = "Level 01 - Cave";
        [SerializeField] private string _sceneName = "Level_01_Cave";
        [SerializeField] private int _order;

        [Header("Presentation")]
        [TextArea(2, 4)]
        [SerializeField] private string _objective = "Explore the cave and survive.";
        [SerializeField] private Sprite _loadingImage;

        [Header("Audio")]
        [SerializeField] private AudioClip _music;
        [SerializeField] private AudioClip _ambience;

        [Header("Progression")]
        [SerializeField] private bool _unlockedByDefault = true;

        public string Id => _id;
        public string DisplayName => _displayName;
        public string SceneName => _sceneName;
        public int Order => _order;
        public string Objective => _objective;
        public Sprite LoadingImage => _loadingImage;
        public AudioClip Music => _music;
        public AudioClip Ambience => _ambience;
        public bool UnlockedByDefault => _unlockedByDefault;
        public bool HasValidSceneName => !string.IsNullOrEmpty(_sceneName);
    }
}
