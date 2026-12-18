using DG.Tweening;
using UnityEngine;

namespace Code.UI
{
    public class Fading : MonoBehaviour
    {
        [SerializeField] private float fadeDuration = 1.5f;
        private CanvasGroup canvasGroup;

        void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        void Start()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.DOFade(1f, fadeDuration);

        }
    }
}