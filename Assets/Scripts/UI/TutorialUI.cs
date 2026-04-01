using UnityEngine;
using UnityEngine.UI;

namespace HouseOfGains.UI
{
    public class TutorialUI : MonoBehaviour
    {
        [Header("Tutorial Pages")]
        [Tooltip("Drag all your page objects (Panels) here in order")]
        [SerializeField] private GameObject[] pages;

        [Header("Navigation Buttons")]
        [SerializeField] private Button nextButton;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button exitButton;

        private int currentPageIndex = 0;

        private void Start()
        {
            if (nextButton != null) nextButton.onClick.AddListener(NextPage);
            if (previousButton != null) previousButton.onClick.AddListener(PreviousPage);
            if (exitButton != null) exitButton.onClick.AddListener(ExitTutorial);

            ShowPage(0);
        }

        private void NextPage()
        {
            if (currentPageIndex < pages.Length - 1)
            {
                currentPageIndex++;
                ShowPage(currentPageIndex);
            }
        }

        private void PreviousPage()
        {
            if (currentPageIndex > 0)
            {
                currentPageIndex--;
                ShowPage(currentPageIndex);
            }
        }

        private void ShowPage(int index)
        {
            if (pages == null || pages.Length == 0) return;

            
            for (int i = 0; i < pages.Length; i++)
            {
                if (pages[i] != null)
                {
                    pages[i].SetActive(i == index);
                }
            }

            
            if (previousButton != null) previousButton.interactable = (index > 0);
            if (nextButton != null) nextButton.interactable = (index < pages.Length - 1);
        }

        private void ExitTutorial()
        {
            
            currentPageIndex = 0;
            ShowPage(0);

            gameObject.SetActive(false);
        }
    }
}