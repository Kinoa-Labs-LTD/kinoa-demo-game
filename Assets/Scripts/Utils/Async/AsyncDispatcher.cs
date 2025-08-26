using UnityEngine;

namespace Utils.Async
{
    public class AsyncDispatcher : MonoBehaviour
    {
        private static AsyncDispatcher instance;

        public static AsyncDispatcher Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GameObject("AsyncDispatcher")
                        .AddComponent<AsyncDispatcher>();
                }

                return instance;
            }
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}