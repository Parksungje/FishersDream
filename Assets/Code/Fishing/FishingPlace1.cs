using System;
using System.Collections;
using Code.Core;
using Code.ETC;
using Code.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace Code.Fishing
{
    public class FishingPlace1 : MonoBehaviour
    {
       [SerializeField] private UIManager uiManager;

       private void OnTriggerEnter(Collider col)
        {
            uiManager.ShowChatUI("낚시터로 이동중...");
            StartCoroutine(WaitForFade());
        }

        private IEnumerator WaitForFade()
        {
            yield return new WaitForSeconds(1.5f);
            SceneManager.LoadScene("FishingPlaceScene1");
        }
    }
}