using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.ETC
{
    public class FadeController : MonoBehaviour
    {
        [SerializeField] private Image _fadeImage;
        [SerializeField] public float _fadeDuration = 0.5f;
        private readonly int _valueHash = Shader.PropertyToID("_Value");
        public float FadeDuration { get; set; }

        private void Awake()
        {
            _fadeImage.material = new Material(_fadeImage.material);
            HandleFadeEvent(true);
        }

        public void HandleFadeEvent(bool isFadeIn)
        {
            float fadeValue = isFadeIn ? 2.5f : 0f;
            float startValue = isFadeIn ? 0f : 2.5f;

            _fadeImage.material.SetFloat(_valueHash, startValue);

            var tweenCore = _fadeImage.material.DOFloat(fadeValue, _valueHash, _fadeDuration);

            if (!isFadeIn)
            {
                tweenCore.OnComplete(() =>
                {
                    _fadeImage.material.SetFloat(_valueHash, 0f);
                });
            }
        }

    }
}