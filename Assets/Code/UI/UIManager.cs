using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.UI
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private float showTime = 3.0f;
        private ChatUI chatUI;
        private float time = 0.0f;
        private bool isShow = false;
        private void Awake()
        {
            chatUI = GetComponentInChildren<ChatUI>();
        }

        
        private void Update()
        {
            if(isShow && Time.time > time + showTime )
            {
                chatUI.Hide();
                isShow = false;
            }
        }
        
        public void ShowChatUI(string MainText)
        {
            if (!isShow)
            {
                chatUI.Show();
            }
            isShow = true;  
            time = Time.time;
            chatUI.PlayText(MainText);
        }
        


    }
}
