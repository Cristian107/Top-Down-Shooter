using UnityEngine;

namespace SciFiDungeon.Core
{
    public abstract class PersistentSingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        public static T Instance { get; private set; }

        protected virtual bool KeepAliveBetweenScenes => true;

        protected virtual void Awake()
        {
            T self = this as T;

            if (Instance != null && Instance != self)
            {
                Destroy(gameObject);
                return;
            }

            Instance = self;

            if (KeepAliveBetweenScenes)
            {
                DontDestroyOnLoad(gameObject);
            }

            OnAwake();
        }

        protected virtual void OnAwake()
        {
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this as T)
            {
                Instance = null;
            }
        }
    }
}
