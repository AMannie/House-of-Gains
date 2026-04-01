using UnityEngine;
using TMPro;
using HouseOfGains.Economy;
using HouseOfGains.Audio;

namespace HouseOfGains.World
{
    public class ElevatorInteraction : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject interactPrompt;
        [SerializeField] private TextMeshProUGUI promptText;
        [Header("Interaction")]
        public float interactRange = 2f;
        [SerializeField] private string specificNextScene = "";
        [Header("Audio")]
        [SerializeField] private AudioClip elevatorDingSound;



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

                if (player != null)
                {
                    playerTransform = player.transform;
                }
                else return;
            }

            float dist = Vector2.Distance(transform.position, playerTransform.position);
            bool inRange = dist <= interactRange;

            if (interactPrompt != null)
            {
                interactPrompt.SetActive(inRange);

                if (inRange && promptText != null)
                {
                    if (EconomyManager.Instance != null)
                    {
                        if (EconomyManager.Instance.HasMetThreshold())
                        {
                            promptText.text = "[E] Next Floor";
                            promptText.color = Color.green;
                        }
                        else
                        {
                            promptText.text = $"Need {EconomyManager.Instance.FloorChipThreshold} Chips!";
                            promptText.color = Color.red;
                        }
                    }
                    else
                    {
                        promptText.text = "[E] Test Elevator";
                        promptText.color = Color.yellow;
                    }
                }
            }

            if (inRange && Input.GetKeyDown(KeyCode.E))
            {
                bool canProceed = false;

                if (EconomyManager.Instance != null)
                {
                    if (EconomyManager.Instance.HasMetThreshold())
                    {
                        canProceed = true;
                    }
                }
                else
                {
                    canProceed = true;
                }

                if (canProceed)
                {
                    if (AudioManager.Instance != null && elevatorDingSound != null)
                    {
                        AudioManager.Instance.PlaySFX(elevatorDingSound);
                    }

                    if (!string.IsNullOrEmpty(specificNextScene))
                    {
                        GameController.Instance.LoadSceneByName(specificNextScene);
                    }
                    else
                    {
                        GameController.Instance.LoadNextFloor();
                    }
                }
            }
        }
    }
}