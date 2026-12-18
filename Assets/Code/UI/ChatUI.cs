using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using KoreanTyper;
namespace Code
{
    public class ChatUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI mainText;
        private string mainstring;
        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }
    
        public void PlayText(string mainText)
        {
            if (this == null || !gameObject.activeInHierarchy) return;
            StopAllCoroutines();
            this.mainstring = mainText;
            StartCoroutine(TypingCoroutine(mainstring));
        }
        public IEnumerator TypingCoroutine(string str) {
            mainText.SetText(string.Empty);
            int strTypingLength = str.GetTypingLength();        
            for(int  i = 0 ; i <= strTypingLength ; i ++ ) {    
                mainText.SetText(str.Typing(i));                   
                yield return new WaitForSeconds(0.03f);          
            }
        }

        public void Hide()
        {
            rectTransform.DOLocalMoveY(-450, 0.5f);
        }
        public void Show()
        {
            rectTransform.DOLocalMoveY(-50, 0.5f);
        }
    }
    
}