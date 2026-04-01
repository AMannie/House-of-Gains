using UnityEngine;
using UnityEngine.SceneManagement;
using HouseOfGains.Economy;

namespace HouseOfGains.World
{
    public class FlappyBirdInteraction : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private GameObject interactPrompt;
        public string flappySceneName = "FlappyBirdLevel";
        [Header("Interaction")]
        public float interactRange = 3f;



        private Transform playerTransform;

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }


        private void Update()
        {
            if (playerTransform == null)
            {

                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) playerTransform = player.transform;
                else return;
            }


            float dist = Vector2.Distance(transform.position, playerTransform.position);
            bool inRange = dist <= interactRange;

            if (interactPrompt != null)
            {
                interactPrompt.SetActive(inRange);
            }


            if (inRange && Input.GetKeyDown(KeyCode.E))
            {
                if (EconomyManager.Instance.TrySpendToken())
                {
                    PlayerPrefs.SetString("LastCasinoFloor", SceneManager.GetActiveScene().name);
                    PlayerPrefs.Save();
                    SceneManager.LoadScene(flappySceneName);
                }
            }
        }
    }
}