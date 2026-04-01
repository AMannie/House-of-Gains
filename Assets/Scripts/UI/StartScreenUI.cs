using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HouseOfGains.UI
{
    public class StartScreenUI : MonoBehaviour
    {
        [Header("Main Menu Buttons")]
        [SerializeField] private Button playButton;

        private void Start()
        {
            
            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayClicked);
            }
        }

        private void OnPlayClicked()
        {
            SceneManager.LoadScene("IntroScene");
        }
    }
}