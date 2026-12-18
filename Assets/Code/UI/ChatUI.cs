using System.Collections;
using DG.Tweening;
using KoreanTyper;
using TMPro;
using UnityEngine;

namespace Code.UI
{
    public class ChatUI : MonoBehaviour
    {
        private const float TypingInterval = 0.03f;
        private const float HiddenY = -450f;
        private const float ShownY = -50f;
        private const float SlideDuration = 0.5f;

        [SerializeField] private TextMeshProUGUI mainText;

        private RectTransform _rectTransform;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void PlayText(string text)
        {
            if (!gameObject.activeInHierarchy) return;
            StopAllCoroutines();
            StartCoroutine(TypingCoroutine(text));
        }

        public void Show() => _rectTransform.DOLocalMoveY(ShownY, SlideDuration);

        public void Hide() => _rectTransform.DOLocalMoveY(HiddenY, SlideDuration);

        private IEnumerator TypingCoroutine(string text)
        {
            mainText.SetText(string.Empty);
            int length = text.GetTypingLength();
            for (int i = 0; i <= length; i++)
            {
                mainText.SetText(text.Typing(i));
                yield return new WaitForSeconds(TypingInterval);
            }
        }
    }
}
