using HouseOfGains.Dealers;
using HouseOfGains.Economy;
using HouseOfGains.MiniGames;
using HouseOfGains.MiniGames.Cards;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using HouseOfGains.Dealers;

namespace HouseOfGains.UI
{
    
    public class BlackjackUI : MonoBehaviour
    {

        [Header("Panels")]
        [SerializeField] private GameObject bettingPanel;
        [SerializeField] private GameObject gamePanel;
        [SerializeField] private GameObject resultPanel;

        [Header("Betting Panel")]
        [SerializeField] private TMP_InputField betInputField;
        [SerializeField] private Slider betSlider;
        [SerializeField] private Button confirmBetButton;
        [SerializeField] private TextMeshProUGUI buyInWarningText;
        [SerializeField] private TextMeshProUGUI chipTotalLabel;
        [SerializeField] private Button backButton;

        [Header("HUD")]
        [SerializeField] private TextMeshProUGUI roundNumberText;   
        [SerializeField] private TextMeshProUGUI chipTotalText;    

        [Header("Card Areas")]
        [SerializeField] private Transform dealerCardArea;
        [SerializeField] private Transform playerCardArea;
        [SerializeField] private Transform splitCardArea;
        [SerializeField] private GameObject splitHandContainer;
        [SerializeField] private TextMeshProUGUI dealerValueText;
        [SerializeField] private TextMeshProUGUI playerValueText;
        [SerializeField] private TextMeshProUGUI splitValueText;

        [Header("Card Prefab")]
        [SerializeField] private GameObject cardPrefab;

        [Header("Action Buttons")]
        [SerializeField] private Button hitButton;
        [SerializeField] private Button standButton;
        [SerializeField] private Button doubleDownButton;
        [SerializeField] private Button splitButton;
        [SerializeField] private Button surrenderButton;

        [Header("Result Panel")]
        [SerializeField] private TextMeshProUGUI resultTitleText;   
        [SerializeField] private TextMeshProUGUI payoutText;        
        [SerializeField] private Button continueButton;

        [Header("Dealer Display")]
        [SerializeField] private TextMeshProUGUI dealerNameText;

        private int tokenCost;
        private bool hasPlayedRound = false;
        private BlackjackGame game;
        private EconomyManager economy;
        private int maxBet;
        private int minBet;

        public void Initialise(BlackjackGame blackjackGame, EconomyManager economyManager, DealerConfig dealer)
        {
            tokenCost = 1 + (dealer != null ? dealer.extraTokenCost : 0);
            hasPlayedRound = false;
            game = blackjackGame;
            economy = economyManager;

            if (dealer != null && dealerNameText != null)
            {
                
                dealerNameText.text = "Dealer: " + dealer.dealerName;
            }

            economy.OnChipsChanged += UpdateChipDisplay;
            UpdateChipDisplay(economy.Chips);

            game.OnStateChanged += HandleStateChanged;
            game.OnPlayerHandUpdated += HandlePlayerHandUpdated;
            game.OnDealerHandUpdated += HandleDealerHandUpdated;
            game.OnRoundComplete += HandleRoundComplete;
            game.OnCanSplit += SetSplitButtonActive;

            hitButton.onClick.AddListener(OnHit);
            standButton.onClick.AddListener(OnStand);
            doubleDownButton.onClick.AddListener(OnDoubleDown);
            splitButton.onClick.AddListener(OnSplit);
            surrenderButton.onClick.AddListener(OnSurrender);
            confirmBetButton.onClick.AddListener(OnConfirmBet);
            continueButton.onClick.AddListener(OnContinue);
            backButton.onClick.AddListener(OnBack);
          
            betSlider.onValueChanged.AddListener(OnSliderChanged);
            betInputField.onEndEdit.AddListener(OnBetInputChanged);

            SetupBettingPanel();
        }

        private void OnBack()
        {
            if (!hasPlayedRound && economy != null)
            {
                for (int i = 0; i < tokenCost; i++)
                {
                    economy.AddToken();
                }
            }
            game.EndGame();
        }
        private void SetupBettingPanel()
        {
            minBet = economy.GetBuyIn();
            maxBet = economy.Chips;

            betSlider.minValue = minBet;
            betSlider.maxValue = maxBet;
            betSlider.value = minBet;
            betInputField.text = minBet.ToString();

            buyInWarningText.text = $"Minimum buy-in: {minBet} chips";
            buyInWarningText.gameObject.SetActive(true);

            chipTotalLabel.text = $"Chips: {economy.Chips}";

            ShowPanel(bettingPanel);
        }

        private void OnSliderChanged(float value)
        {
            betInputField.text = Mathf.RoundToInt(value).ToString();
        }

        private void OnBetInputChanged(string value)
        {
            if (int.TryParse(value, out int bet))
            {
                bet = Mathf.Clamp(bet, minBet, maxBet);
                betSlider.value = bet;
                betInputField.text = bet.ToString();
            }
        }

        private void OnConfirmBet()
        {
            Debug.Log($"[BlackjackUI] Confirm Bet clicked. Chips: {economy.Chips}");
            hasPlayedRound = true;
            maxBet = economy.Chips;
            if (maxBet <= 0) maxBet = 9999;
            if (!int.TryParse(betInputField.text, out int bet)) { Debug.Log("[BlackjackUI] Parse failed"); return; }
            bet = Mathf.Clamp(bet, minBet, maxBet);
            Debug.Log($"[BlackjackUI] Bet: {bet}, Valid: {economy.ValidateBet(bet)}");
            if (!economy.ValidateBet(bet)) { buyInWarningText.text = "Not enough chips!"; return; }
            game.InitialiseGame();
            game.PlaceBet(bet);
            Debug.Log("[BlackjackUI] Showing game panel...");
            ShowPanel(gamePanel);
        }

        private void HandlePlayerHandUpdated(List<Card> hand, bool isSplit)
        {
            Transform area = isSplit ? splitCardArea : playerCardArea;
            RenderCards(area, hand);

            int val = BlackjackGame.HandValue(hand);
            if (isSplit) splitValueText.text = $"Split: {val}";
            else playerValueText.text = $"You: {val}";
        }

        private void HandleDealerHandUpdated(List<Card> hand)
        {
            RenderCards(dealerCardArea, hand);
            int visibleVal = 0;
            bool hasHidden = false;
            foreach (var c in hand)
            {
                if (c.faceDown) { hasHidden = true; continue; }
                visibleVal += c.BlackjackValue();
            }
            dealerValueText.text = hasHidden ? $"Dealer: {visibleVal}+" : $"Dealer: {BlackjackGame.HandValue(hand)}";
        }

        private void RenderCards(Transform area, List<Card> hand)
        {
            foreach (Transform cardArea in area)
                foreach (Transform child in cardArea)
                    Destroy(child.gameObject);

            for (int i = 0; i < hand.Count && i < area.childCount; i++)
            {
                Card card = hand[i];
                Transform cardArea = area.GetChild(i);

                GameObject cardObj = Instantiate(cardPrefab, cardArea);

                string spritePath = "";
                if (card.faceDown == true)
                {
                    spritePath = "Cards/card_back";
                } else
                {
                    spritePath = card.SpriteName();
                }
                Debug.Log("Sprite path: "+ spritePath + " - check");
                Sprite sprite = Resources.Load<Sprite>(spritePath);
                var image = cardObj.GetComponent<Image>();
                //if (image && sprite) image.sprite = sprite;
                if (image && sprite)
                {
                  image.sprite = sprite;  
                } else
                {
                    Debug.Log("Error, with image or sprite");
                }
                var label = cardObj.GetComponentInChildren<TextMeshProUGUI>();
                label.text = "";
            }
        }


        private void HandleStateChanged()
        {
            UpdateRoundDisplay();
            bool playerTurn = game.State == BlackjackGame.BlackjackState.PlayerTurn;
            hitButton.interactable = playerTurn;
            standButton.interactable = playerTurn;
            doubleDownButton.interactable = playerTurn;
            surrenderButton.interactable = playerTurn && game.PlayerHand.Count == 2;
        }

        private void SetSplitButtonActive(bool canSplit)
        {
            splitButton.interactable = canSplit;
        }

        private void HandleRoundComplete(BlackjackGame.RoundResult result, int payout)
        {
            string title = result switch
            {
                BlackjackGame.RoundResult.Blackjack => "BLACKJACK!",
                BlackjackGame.RoundResult.PlayerWin => "YOU WIN!",
                BlackjackGame.RoundResult.DealerBust => "DEALER BUST!",
                BlackjackGame.RoundResult.Push => "PUSH",
                BlackjackGame.RoundResult.Surrender => "SURRENDER",
                BlackjackGame.RoundResult.PlayerBust => "BUST!",
                _ => "DEALER WINS"
            };

            resultTitleText.text = title;
            payoutText.text = payout > 0 ? $"+ {payout}" : $"- {game.GetPayout()}";

            StartCoroutine(ShowResultAfterDelay(0.8f));
        }

        private IEnumerator ShowResultAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            ShowPanel(resultPanel);
        }

        private void OnHit() => game.Hit();
        private void OnStand() => game.Stand();
        private void OnDoubleDown() => game.DoubleDown();
        private void OnSplit() => game.Split();
        private void OnSurrender() => game.Surrender();

        private void OnContinue()
        {
            game.EndGame();
        }


        private void UpdateChipDisplay(int chips)
        {
            chipTotalText.text = $"Chips: {chips}";
        }

        private void UpdateRoundDisplay()
        {
      
            var prop = game.GetType().GetProperty("RoundNumber",
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Instance);
            if (prop != null)
                roundNumberText.text = $"ROUND {prop.GetValue(game)}";
        }

        
        private void ShowPanel(GameObject target)
        {
            bettingPanel.SetActive(target == bettingPanel);
            gamePanel.SetActive(target == gamePanel);
            resultPanel.SetActive(target == resultPanel);
        }

        private void OnDestroy()
        {
            if (economy) economy.OnChipsChanged -= UpdateChipDisplay;
            if (game == null) return;
            game.OnStateChanged -= HandleStateChanged;
            game.OnPlayerHandUpdated -= HandlePlayerHandUpdated;
            game.OnDealerHandUpdated -= HandleDealerHandUpdated;
            game.OnRoundComplete -= HandleRoundComplete;
            game.OnCanSplit -= SetSplitButtonActive;
        }
    }
}