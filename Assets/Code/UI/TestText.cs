using System.Collections;
using KoreanTyper;
using TMPro;
using UnityEngine;

namespace Code
{
    public class TestText : MonoBehaviour
    {
        public TextMeshProUGUI textmesh;
        private void Start() {
            StartCoroutine(TypingCoroutine("낚시터로 이동하시겠습니까?"));
        }
        public IEnumerator TypingCoroutine(string str) {
            textmesh.SetText(string.Empty);
            yield return new WaitForSeconds(1f);
            int strTypingLength = str.GetTypingLength();        
            for(int  i = 0 ; i <= strTypingLength ; i ++ ) {    
                textmesh.SetText(str.Typing(i));                   
                yield return new WaitForSeconds(0.03f);          
            }
        }
    }
}
