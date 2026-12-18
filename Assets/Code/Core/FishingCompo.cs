using UnityEngine;

namespace Code.Core
{
    public class FishingCompo : MonoBehaviour
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}   