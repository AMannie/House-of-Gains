using UnityEngine;
using HouseOfGains.Economy;
using HouseOfGains.MiniGames;
using HouseOfGains.UI;
using HouseOfGains.Dealers; 

namespace HouseOfGains.World
{
    public class RouletteTableInteraction : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private GameObject rouletteUIPrefab;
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
                currentDealer = availableDealers[Random.Range(0, availableDealers.Length)];
                Debug.Log($"[RouletteTable] The dealer is now: {currentDealer.name}");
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
                    for (int i = 0; i < totalTokenCost; i++) EconomyManager.Instance.TrySpendToken();

                    Debug.Log("[RouletteTable] Tokens spent! Starting session...");
                    if (interactPrompt != null) interactPrompt.SetActive(false);
                    StartSession();
                }
                else
                {
                    Debug.Log($"[RouletteTable] Not enough Tokens! {currentDealer.name} requires {totalTokenCost}.");
                }
            }
        }

        private void StartSession()
        {
            sessionActive = true;
            GameController.Instance.SetPlayerCanMove(false);
            uiInstance = Instantiate(rouletteUIPrefab);

            RouletteGame game = uiInstance.GetComponent<RouletteGame>();

            DealerConfig config = currentDealer != null ? currentDealer : ScriptableObject.CreateInstance<DealerConfig>();
            DealerModifier dealer = new DealerModifier(config);

            game.Inject(EconomyManager.Instance, dealer);
            game.OnGameEnded += EndSession;

            RouletteUI uiScript = uiInstance.GetComponent<RouletteUI>();
            if (uiScript != null)
            {
                uiScript.Initialise(game, EconomyManager.Instance, config);
            }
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