using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using HouseOfGains.Economy;

namespace HouseOfGains.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI reasonText;
        [SerializeField] private Button restartButton;

        private void Start()
        {
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(OnRestartClicked);
            }
        }

        public void Setup(string reason)
        {
            if (reasonText != null)
            {
                reasonText.text = reason;
            }
        }

        private void OnRestartClicked()
        {
           
            Time.timeScale = 1f;

            EconomyManager.Instance.StartNewRun();

            GameController.Instance.SetPlayerCanMove(true);

            if (HouseOfGains.Audio.AudioManager.Instance != null)
            {
                HouseOfGains.Audio.AudioManager.Instance.PlayDefaultBGM();
            }

            Destroy(gameObject);

            SceneManager.LoadScene("StartScreen");
        }
    }
}