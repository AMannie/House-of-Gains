using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HouseOfGains.MiniGames;
using HouseOfGains.Economy;
using HouseOfGains.Dealers;

namespace HouseOfGains.UI
{
    public class RouletteUI : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject BettingPanel;
        [SerializeField] private GameObject GamePanel;
        [SerializeField] private GameObject ResultPanel;

        [Header("Betting Panel")]
        [SerializeField] private TMP_InputField BetInputField;
        [SerializeField] private Slider BetSlider;
        [SerializeField] private Button ConfirmBetButton;
        [SerializeField] private TextMeshProUGUI BuyInWarningText;
        [SerializeField] private TextMeshProUGUI ChipTotalText;
        [SerializeField] private Button backButton;

        [Header("Dealer Display")]
        [SerializeField] private TextMeshProUGUI dealerNameText;

        [Header("Game Panel")]
        [SerializeField] private Button RedButton;
        [SerializeField] private Button BlackButton;
        [SerializeField] private Button OddButton;
        [SerializeField] private Button EvenButton;
        [SerializeField] private Button Dozen1Button;
        [SerializeField] private Button Dozen2Button;
        [SerializeField] private Button Dozen3Button;
        [SerializeField] private Button SpinButton;
        [SerializeField] private Image ColourBox;
        [SerializeField] private TextMeshProUGUI SpunNumberText;
        [SerializeField] private List<Button> NumberButtons;

        [Header("Result Panel")]
        [SerializeField] private TextMeshProUGUI ResultText;
        [SerializeField] private TextMeshProUGUI ResultTitleText;
        [SerializeField] private TextMeshProUGUI PayoutText;
        [SerializeField] private Button ContinueButton;

        [Header("Colors")]
        [SerializeField] private Color RedColor;
        [SerializeField] private Color BlackColor;
        [SerializeField] private Color GreenColor;

        private RouletteGame game;
        private EconomyManager economy;

        private int tokenCost;
        private bool hasPlayedRound = false;
        private int minBet;
        private int maxBet;
        private object currentChoice;
        private int storedBetAmount = 0;

        public void Initialise(RouletteGame rouletteGame, EconomyManager economyManager, DealerConfig dealer)
        {
            tokenCost = 1 + (dealer != null ? dealer.extraTokenCost : 0);
            hasPlayedRound = false;
            game = rouletteGame;
            economy = economyManager;

            BlackColor = Color.black;

            if (dealer != null && dealerNameText != null)
            {
                dealerNameText.text = "Dealer: " + dealer.dealerName;
            }

            economy.OnChipsChanged += UpdateChipDisplay;
            UpdateChipDisplay(economy.Chips);

            if (ConfirmBetButton != null) ConfirmBetButton.onClick.AddListener(OnConfirmBet);
            if (ContinueButton != null) ContinueButton.onClick.AddListener(OnContinue);
            if (SpinButton != null) SpinButton.onClick.AddListener(OnSpin);
            if (backButton != null) backButton.onClick.AddListener(OnBack);

            if (RedButton != null) RedButton.onClick.AddListener(() => OnChooseBet(RouletteGame.BetType.Red));
            if (BlackButton != null) BlackButton.onClick.AddListener(() => OnChooseBet(RouletteGame.BetType.Black));
            if (OddButton != null) OddButton.onClick.AddListener(() => OnChooseBet(RouletteGame.BetType.Odd));
            if (EvenButton != null) EvenButton.onClick.AddListener(() => OnChooseBet(RouletteGame.BetType.Even));

            if (Dozen1Button != null) Dozen1Button.onClick.AddListener(() => OnChooseBet(RouletteGame.BetType.Dozen1));
            if (Dozen2Button != null) Dozen2Button.onClick.AddListener(() => OnChooseBet(RouletteGame.BetType.Dozen2));
            if (Dozen3Button != null) Dozen3Button.onClick.AddListener(() => OnChooseBet(RouletteGame.BetType.Dozen3));

            if (NumberButtons != null)
            {
                for (int i = 0; i < NumberButtons.Count; i++)
                {
                    int number = i;
                    if (NumberButtons[i] != null) NumberButtons[i].onClick.AddListener(() => OnChooseBet(number));
                }
            }

            if (BetSlider != null) BetSlider.onValueChanged.AddListener(OnSliderChanged);
            if (BetInputField != null) BetInputField.onEndEdit.AddListener(OnBetInputChanged);

            currentChoice = null;
            HighlightSelection();

            SetupBettingPanel();
        }

        private void OnBack()
        {
            if (economy != null) economy.OnChipsChanged -= UpdateChipDisplay;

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

            if (BetSlider != null)
            {
                BetSlider.minValue = minBet;
                BetSlider.maxValue = maxBet;
                BetSlider.value = minBet;
            }

            if (BetInputField != null) BetInputField.text = minBet.ToString();
            if (BuyInWarningText != null) BuyInWarningText.text = $"Minimum buy-in: {minBet} chips";

            ShowPanel(BettingPanel);
        }

        private void OnConfirmBet()
        {
            hasPlayedRound = true;
            if (!int.TryParse(BetInputField.text, out int bet)) return;
            bet = Mathf.Clamp(bet, minBet, maxBet);

            if (!economy.ValidateBet(bet))
            {
                if (BuyInWarningText != null) BuyInWarningText.text = "Not enough chips!";
                return;
            }

            storedBetAmount = bet;

            game.InitialiseGame();
            game.PlaceBet(bet);

            EnableBetTypeButtons(true);
            if (SpinButton != null) SpinButton.interactable = false;

            ShowPanel(GamePanel);
        }

        private void OnChooseBet(object choice)
        {
            if (!game.IsActive()) return;

            currentChoice = choice;
            HighlightSelection();
            if (SpinButton != null) SpinButton.interactable = true;

            if (choice is int number) game.SetBetNumber(number);
            else if (choice is RouletteGame.BetType type)
            {
                switch (type)
                {
                    case RouletteGame.BetType.Red:
                    case RouletteGame.BetType.Black:
                        game.SetBetTypeRedBlack(type);
                        break;
                    case RouletteGame.BetType.Odd:
                    case RouletteGame.BetType.Even:
                        game.SetBetTypeOddEven(type);
                        break;
                    case RouletteGame.BetType.Dozen1:
                    case RouletteGame.BetType.Dozen2:
                    case RouletteGame.BetType.Dozen3:
                        game.SetBetTypeDozen(type);
                        break;
                }
            }
        }

        private void HighlightSelection()
        {
            if (RedButton != null) RedButton.image.color = Color.white;
            if (BlackButton != null) BlackButton.image.color = Color.white;
            if (OddButton != null) OddButton.image.color = Color.white;
            if (EvenButton != null) EvenButton.image.color = Color.white;
            if (Dozen1Button != null) Dozen1Button.image.color = Color.white;
            if (Dozen2Button != null) Dozen2Button.image.color = Color.white;
            if (Dozen3Button != null) Dozen3Button.image.color = Color.white;

            if (NumberButtons != null)
            {
                foreach (var btn in NumberButtons) if (btn != null) btn.image.color = Color.white;
            }

            if (currentChoice is int number && NumberButtons != null && number < NumberButtons.Count && NumberButtons[number] != null)
            {
                NumberButtons[number].image.color = Color.yellow;
            }
            else if (currentChoice is RouletteGame.BetType type)
            {
                switch (type)
                {
                    case RouletteGame.BetType.Red: if (RedButton != null) RedButton.image.color = Color.yellow; break;
                    case RouletteGame.BetType.Black: if (BlackButton != null) BlackButton.image.color = Color.yellow; break;
                    case RouletteGame.BetType.Odd: if (OddButton != null) OddButton.image.color = Color.yellow; break;
                    case RouletteGame.BetType.Even: if (EvenButton != null) EvenButton.image.color = Color.yellow; break;
                    case RouletteGame.BetType.Dozen1: if (Dozen1Button != null) Dozen1Button.image.color = Color.yellow; break;
                    case RouletteGame.BetType.Dozen2: if (Dozen2Button != null) Dozen2Button.image.color = Color.yellow; break;
                    case RouletteGame.BetType.Dozen3: if (Dozen3Button != null) Dozen3Button.image.color = Color.yellow; break;
                }
            }
        }

        private void OnSpin()
        {
            if (SpinButton != null) SpinButton.interactable = false;
            EnableBetTypeButtons(false);
            StartCoroutine(SpinAnimation());
        }

        private IEnumerator SpinAnimation()
        {
            int cycles = 30;
            int spunNumber = 0;
            bool isRed = false;

            for (int i = 0; i < cycles; i++)
            {
                spunNumber = Random.Range(0, 37);
                isRed = spunNumber != 0 && game.IsRed(spunNumber);

                if (SpunNumberText != null) SpunNumberText.text = spunNumber.ToString();
                if (ColourBox != null) ColourBox.color = spunNumber == 0 ? GreenColor : isRed ? RedColor : BlackColor;

                yield return new WaitForSeconds(0.03f + i * 0.002f);
            }

            game.Spin();

            bool playerWon = game.CheckPlayerWin();
            spunNumber = game.GetLastSpunNumber();

            int finalPayout = game.GetPayout();

            if (ResultText != null) ResultText.text = playerWon ? "YOU WON!" : "YOU LOST!";
            if (SpunNumberText != null) SpunNumberText.text = spunNumber.ToString();
            if (ColourBox != null) ColourBox.color = spunNumber == 0 ? GreenColor : game.IsRed(spunNumber) ? RedColor : BlackColor;

            yield return new WaitForSeconds(0.5f);

            if (ResultTitleText != null) ResultTitleText.text = playerWon ? "Victory!" : "Defeat!";

            if (PayoutText != null) PayoutText.text = finalPayout > 0 ? $"+ {finalPayout}" : $"- {storedBetAmount}";

            ShowPanel(ResultPanel);
        }

        private void OnContinue()
        {
            if (economy != null) economy.OnChipsChanged -= UpdateChipDisplay;
            game.EndGame();

            if (BettingPanel != null) BettingPanel.SetActive(false);
            if (GamePanel != null) GamePanel.SetActive(false);
            if (ResultPanel != null) ResultPanel.SetActive(false);
        }

        private void EnableBetTypeButtons(bool enable)
        {
            if (RedButton != null) RedButton.interactable = enable;
            if (BlackButton != null) BlackButton.interactable = enable;
            if (OddButton != null) OddButton.interactable = enable;
            if (EvenButton != null) EvenButton.interactable = enable;
            if (Dozen1Button != null) Dozen1Button.interactable = enable;
            if (Dozen2Button != null) Dozen2Button.interactable = enable;
            if (Dozen3Button != null) Dozen3Button.interactable = enable;

            if (NumberButtons != null)
            {
                foreach (var btn in NumberButtons) if (btn != null) btn.interactable = enable;
            }
        }

        private void UpdateChipDisplay(int chips)
        {
            if (ChipTotalText != null) ChipTotalText.text = $"Chips: {chips}";
            maxBet = chips;
            if (BetSlider != null) BetSlider.maxValue = maxBet;
        }

        private void ShowPanel(GameObject target)
        {
            if (BettingPanel != null) BettingPanel.SetActive(target == BettingPanel);
            if (GamePanel != null) GamePanel.SetActive(target == GamePanel);
            if (ResultPanel != null) ResultPanel.SetActive(target == ResultPanel);
        }

        private void OnSliderChanged(float value)
        {
            if (BetInputField != null) BetInputField.text = Mathf.RoundToInt(value).ToString();
        }

        private void OnBetInputChanged(string value)
        {
            if (int.TryParse(value, out int bet))
            {
                bet = Mathf.Clamp(bet, minBet, maxBet);
                if (BetSlider != null) BetSlider.value = bet;
                if (BetInputField != null) BetInputField.text = bet.ToString();
            }
        }
    }
}