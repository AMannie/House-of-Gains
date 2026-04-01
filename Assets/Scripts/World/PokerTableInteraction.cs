using UnityEngine;
using HouseOfGains.Economy;
using HouseOfGains.MiniGames;
using HouseOfGains.UI;

namespace HouseOfGains.World
{
    // no token cost, no DealerConfig
    public class PokerTableInteraction : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private GameObject pokerUIPrefab;
        [SerializeField] private GameObject interactPrompt;

        [Header("Interaction")]
        public float interactRange = 3f;

        private Transform playerTransform;
        private bool      sessionActive;
        private GameObject uiInstance;

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        private void Update()
        {
            if (playerTransform == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) playerTransform = player.transform;
                else return;
            }

            float dist    = Vector2.Distance(transform.position, playerTransform.position);
            bool  inRange = dist <= interactRange && !sessionActive;

            if (interactPrompt != null)
                interactPrompt.SetActive(inRange);

            if (inRange && Input.GetKeyDown(KeyCode.E))
            {
                if (interactPrompt != null) interactPrompt.SetActive(false);
                StartSession();
            }
        }

        private void StartSession()
        {
            sessionActive = true;
            GameController.Instance.SetPlayerCanMove(false);

            uiInstance = Instantiate(pokerUIPrefab);

            PokerUI   ui   = uiInstance.GetComponent<PokerUI>();
            PokerGame game = uiInstance.AddComponent<PokerGame>();

            game.Inject(EconomyManager.Instance, null);

            ui.Initialise(game, EconomyManager.Instance);

            game.OnGameEnded += EndSession;
        }

        private void EndSession()
        {
            sessionActive = false;
            GameController.Instance.SetPlayerCanMove(true);
            if (uiInstance) Destroy(uiInstance);
        }
    }
}