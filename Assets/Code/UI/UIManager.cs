using UnityEngine;

namespace Code.UI
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private float showTime = 3f;

        private ChatUI _chatUI;
        private float _shownAt;
        private bool _isShowing;

        private void Awake()
        {
            _chatUI = GetComponentInChildren<ChatUI>();
        }

        private void Update()
        {
            if (!_isShowing || Time.time <= _shownAt + showTime) return;
            _chatUI.Hide();
            _isShowing = false;
        }

        public void ShowChatUI(string text)
        {
            if (!_isShowing)
                _chatUI.Show();

            _isShowing = true;
            _shownAt = Time.time;
            _chatUI.PlayText(text);
        }
    }
}
