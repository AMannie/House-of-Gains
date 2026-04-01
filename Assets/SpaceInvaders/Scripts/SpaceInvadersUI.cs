using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HouseOfGains.Economy;

namespace HouseOfGains.UI
{
    public class SpaceInvadersUI : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject BettingPanel;
        [SerializeField] private GameObject ResultPanel;

        [Header("Betting Panel")]
        [SerializeField] private TMP_InputField BetInputField;
        [SerializeField] private Slider BetSlider;
        [SerializeField] private Button ConfirmBetButton;
        [SerializeField] private TextMeshProUGUI BuyInWarningText;
        [SerializeField] private TextMeshProUGUI ChipTotalText;
        [SerializeField] private Button BackButton;

        [Header("Result Panel")]
        [SerializeField] private TextMeshProUGUI ResultTitleText;
        [SerializeField] private TextMeshProUGUI PayoutText;
        [SerializeField] private Button ContinueButton;

        private SpaceInvadersManager game;
        private EconomyManager economy;

        private int minBet;
        private int maxBet;
        private int storedBetAmount = 0;

        public void Initialise(SpaceInvadersManager spaceGame, EconomyManager economyManager)
        {
            game = spaceGame;
            economy = economyManager;

            economy.OnChipsChanged += UpdateChipDisplay;
            UpdateChipDisplay(economy.Chips);

            if (ConfirmBetButton != null) ConfirmBetButton.onClick.AddListener(OnConfirmBet);
            if (ContinueButton != null) ContinueButton.onClick.AddListener(OnContinue);
            if (BackButton != null) BackButton.onClick.AddListener(OnBack);

            if (BetSlider != null) BetSlider.onValueChanged.AddListener(OnSliderChanged);
            if (BetInputField != null) BetInputField.onEndEdit.AddListener(OnBetInputChanged);

            SetupBettingPanel();
        }

        private void SetupBettingPanel()
        {
            minBet = economy.MinimumBuyIn;
            maxBet = economy.Chips;

            if (BetSlider != null)
            {
                BetSlider.minValue = minBet;
                BetSlider.maxValue = Mathf.Max(minBet, maxBet);
                BetSlider.value = minBet;
            }

            if (BetInputField != null) BetInputField.text = minBet.ToString();
            if (BuyInWarningText != null) BuyInWarningText.text = $"Minimum buy-in: {minBet} chips";

            ShowPanel(BettingPanel);
        }

        private void OnConfirmBet()
        {
            if (!int.TryParse(BetInputField.text, out int bet)) return;
            bet = Mathf.Clamp(bet, minBet, maxBet);

            if (!economy.ValidateBet(bet))
            {
                if (BuyInWarningText != null) BuyInWarningText.text = "Not enough chips!";
                return;
            }

            storedBetAmount = bet;
            economy.RemoveChips(bet);

            ShowPanel(null);

            game.StartGameWithBet(bet);
        }

        public void ShowResultScreen(bool victory, int payoutAmount)
        {
            if (ResultTitleText != null) ResultTitleText.text = victory ? "Victory!" : "Defeat!";
            if (PayoutText != null) PayoutText.text = $"Payout: {payoutAmount}";

            if (victory && payoutAmount > 0)
            {
                economy.AddChips(payoutAmount);
            }

            ShowPanel(ResultPanel);
        }

        private void OnContinue()
        {
            if (economy != null) economy.OnChipsChanged -= UpdateChipDisplay;
            game.ExitArcade();
        }

        private void OnBack()
        {
            if (economy != null) economy.OnChipsChanged -= UpdateChipDisplay;
            game.ExitArcade();
        }

        private void ShowPanel(GameObject target)
        {
            if (BettingPanel != null) BettingPanel.SetActive(target == BettingPanel);
            if (ResultPanel != null) ResultPanel.SetActive(target == ResultPanel);
        }

        private void UpdateChipDisplay(int chips)
        {
            if (ChipTotalText != null) ChipTotalText.text = $"Chips: {chips}";
            maxBet = chips;
            if (BetSlider != null) BetSlider.maxValue = Mathf.Max(minBet, maxBet);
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