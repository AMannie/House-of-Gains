using UnityEngine;
using HouseOfGains.Economy;
using HouseOfGains.Dealers;
using HouseOfGains.MiniGames;
using HouseOfGains.UI;

namespace HouseOfGains.World
{
    public class BlackjackTableInteraction : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private GameObject blackjackUIPrefab;
        [SerializeField] private GameObject interactPrompt;
        [Header("Dealer Settings")]
        [SerializeField] private DealerConfig[] availableDealers;
        private DealerConfig currentDealer; 

        [Header("Interaction")]
        public float interactRange = 3f;
        private Transform playerTransform;
        private bool sessionActive;
        private GameObject uiInstance;

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;

            AssignRandomDealer();
        }

        private void AssignRandomDealer()
        {
            if (availableDealers != null && availableDealers.Length > 0)
            {
                int randomIndex = Random.Range(0, availableDealers.Length);
                currentDealer = availableDealers[randomIndex];
                Debug.Log($"[BlackjackTable] dealer : {currentDealer.name}");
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
            bool inRange = dist <= interactRange && !sessionActive;

            if (interactPrompt != null) interactPrompt.SetActive(inRange);

            if (inRange && Input.GetKeyDown(KeyCode.E))
            {
                
                int totalTokenCost = 1 + (currentDealer != null ? currentDealer.extraTokenCost : 0);

                if (EconomyManager.Instance.RoundTokens >= totalTokenCost)
                {
                    for (int i = 0; i < totalTokenCost; i++)
                    {
                        EconomyManager.Instance.TrySpendToken();
                    }

                    if (interactPrompt != null) interactPrompt.SetActive(false);
                    StartSession();
                }
                else
                {
                    Debug.Log($"[BlackjackTable] Not enough Tokens {currentDealer.name} requires {totalTokenCost} tokens.");
                }
            }
        }

        private void StartSession()
        {
            sessionActive = true;
            GameController.Instance.SetPlayerCanMove(false);
            uiInstance = Instantiate(blackjackUIPrefab);

            BlackjackUI ui = uiInstance.GetComponent<BlackjackUI>();
            BlackjackGame game = uiInstance.GetComponent<BlackjackGame>();
            DealerConfig config = currentDealer != null ? currentDealer : ScriptableObject.CreateInstance<DealerConfig>();
            DealerModifier dealer = new DealerModifier(config);
            game.Inject(EconomyManager.Instance, dealer);
            ui.Initialise(game, EconomyManager.Instance, config);

            game.OnGameEnded += EndSession;
        }

        private void EndSession()
        {
            sessionActive = false;
            GameController.Instance.SetPlayerCanMove(true);
            if (uiInstance) Destroy(uiInstance);
            AssignRandomDealer();
        }
    }
}