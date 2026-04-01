using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using HouseOfGains.Economy;

namespace HouseOfGains.UI
{
    public class GameWinUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI reasonText;
        [SerializeField] private Button restartButton;

        private int finalScore;

        

        private void Start()
        {
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(OnRestartClicked);
            }
        }

        public void Setup(string reason, int score)
        {
            finalScore = score;
            if (reasonText != null)
            {
                reasonText.text = $"{reason}\nScore: {score}";
            }
        }

        private void OnRestartClicked()
        {

            Time.timeScale = 1f;

            EconomyManager.Instance.StartNewRun();

            GameController.Instance.SetPlayerCanMove(true);

            Destroy(gameObject);

            SceneManager.LoadScene("StartScreen");
}
    }
}