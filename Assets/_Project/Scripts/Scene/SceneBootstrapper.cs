using UnityEngine;

namespace SciFiDungeon.Core
{
    public class SceneBootstrapper : MonoBehaviour
    {
        [SerializeField] private bool _createManagersIfMissing = true;

        private void Awake()
        {
            if (!_createManagersIfMissing)
            {
                return;
            }

            EnsureManager<GameManager>("GameManager");
            EnsureManager<LevelManager>("LevelManager");
            EnsureManager<AudioManager>("AudioManager");
            EnsureManager<UIManager>("UIManager");
        }

        private T EnsureManager<T>(string objectName) where T : Component
        {
            T existing = FindAnyObjectByType<T>();
            if (existing != null)
            {
                return existing;
            }

            GameObject managerObject = new GameObject(objectName);
            return managerObject.AddComponent<T>();
        }
    }
}
