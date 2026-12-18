using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    public class FadeController : MonoBehaviour
    {
        private const float FullValue = 2.5f;

        [SerializeField] private Image _fadeImage;
        [SerializeField] private float _fadeDuration = 0.5f;

        private readonly int _valueHash = Shader.PropertyToID("_Value");

        private void Awake()
        {
            _fadeImage.material = new Material(_fadeImage.material);
            HandleFadeEvent(true);
        }

        public void HandleFadeEvent(bool isFadeIn)
        {
            float from = isFadeIn ? 0f : FullValue;
            float to = isFadeIn ? FullValue : 0f;

            Material material = _fadeImage.material;
            material.SetFloat(_valueHash, from);
            var tween = material.DOFloat(to, _valueHash, _fadeDuration);

            if (!isFadeIn)
                tween.OnComplete(() => material.SetFloat(_valueHash, 0f));
        }
    }
}
