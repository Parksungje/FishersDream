using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.Core
{
    public abstract class PersistentSingleton<T> : MonoBehaviour where T : PersistentSingleton<T>
    {
        public static T Instance { get; private set; }

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = (T)this;
            if (transform.parent != null)
                transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += HandleSceneLoaded;
            OnInitialized();
        }

        protected virtual void OnDestroy()
        {
            if (Instance != this) return;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            Instance = null;
        }

        protected virtual void OnInitialized() { }

        protected abstract void OnSceneEntered(Scene scene);

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode) => OnSceneEntered(scene);
    }
}
