using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using HouseOfGains.Economy;
using HouseOfGains.MiniGames;
using HouseOfGains.MiniGames.Cards;

namespace HouseOfGains.UI
{
    public class PokerUI : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject gamePanel;
        [SerializeField] private GameObject resultPanel;


        [Header("HUD")]
        [SerializeField] private TextMeshProUGUI chipTotalText;
        [SerializeField] private TextMeshProUGUI dealerChipTotalText;
        [SerializeField] private TextMeshProUGUI roundNumberText;
        [SerializeField] private TextMeshProUGUI potText;
        [SerializeField] private TextMeshProUGUI stateLabel;
        [SerializeField] private TextMeshProUGUI toCallText;
        [SerializeField] private TextMeshProUGUI aiMessageText;


        [Header("Round Result")]
        [SerializeField] private TextMeshProUGUI roundResultText;
        [SerializeField] private float           roundResultDisplayTime = 2.5f;

        [Header("Card Areas")]
        [SerializeField] private Transform playerCardArea;
        [SerializeField] private Transform aiCardArea;
        [SerializeField] private Transform communityCardArea;

        [Header("Card Prefab")]
        [SerializeField] private GameObject cardPrefab;

        [Header("Action Buttons")]
        [SerializeField] private Button checkButton;
        [SerializeField] private Button betButton;
        [SerializeField] private Button raiseButton;
        [SerializeField] private Button callButton;
        [SerializeField] private Button foldButton;

        [Header("Bet Slider")]
        [SerializeField] private Slider          betSlider;
        [SerializeField] private TextMeshProUGUI betAmountText;

        [Header("Result Panel")]
        [SerializeField] private TextMeshProUGUI resultTitleText;
        [SerializeField] private Button          continueButton;

        private PokerGame      game;
        private EconomyManager economy;

        private System.Action<List<Card>>       onPlayerHandUpdated;
        private System.Action<List<Card>, bool> onAIHandUpdated;
        private System.Action<List<Card>>       onCommunityUpdated;

        private Coroutine roundResultCoroutine;

        public void Initialise(PokerGame pokerGame, EconomyManager economyManager)
        {
            game    = pokerGame;
            economy = economyManager;

            economy.OnChipsChanged += OnChipsChanged;
            UpdateChipDisplay(economy.Chips);

            onPlayerHandUpdated = hand           => RenderCards(playerCardArea,    hand);
            onAIHandUpdated     = (hand, reveal) => RenderCards(aiCardArea,        hand);
            onCommunityUpdated  = hand           => RenderCards(communityCardArea, hand);

            game.OnStateChanged      += HandleStateChanged;
            game.OnPlayerHandUpdated += onPlayerHandUpdated;
            game.OnAIHandUpdated     += onAIHandUpdated;
            game.OnCommunityUpdated  += onCommunityUpdated;
            game.OnRoundComplete     += HandleRoundComplete;
            game.OnAIMessage         += ShowAIMessage;
            game.OnGameEnded         += HandleGameEnded;

            checkButton.onClick.AddListener(() => game.PlayerCheck());
            betButton.onClick.AddListener(OnBetClicked);
            raiseButton.onClick.AddListener(OnRaiseClicked);
            callButton.onClick.AddListener(() => game.PlayerCall());
            foldButton.onClick.AddListener(() => game.PlayerFold());
            continueButton.onClick.AddListener(OnContinue);

            betSlider.onValueChanged.AddListener(OnSliderChanged);

            if (roundResultText != null) roundResultText.text = "";

            ShowPanel(gamePanel);
            game.InitialiseGame();
            game.StartRound();
        }

        private void OnBetClicked()
        {
            int amount = Mathf.RoundToInt(betSlider.value);
            game.PlayerBet(amount);
        }

        private void OnRaiseClicked()
        {
            int amount = Mathf.RoundToInt(betSlider.value);
            game.PlayerRaise(amount);
        }

        private void OnSliderChanged(float value)
        {
            if (betAmountText != null)
                betAmountText.text = Mathf.RoundToInt(value).ToString();
        }

        private void OnContinue()
        {
            game.EndGame();
        }

        private void HandleStateChanged()
        {
            UpdateHUD();
            UpdateActionButtons();
            RefreshSliderRange();
        }

        private void HandleRoundComplete(PokerGame.RoundResult result, int payout)
        {
            SetActionButtonsInteractable(false);

            if (roundResultText != null)
            {
                roundResultText.text = result switch
                {
                    PokerGame.RoundResult.PlayerWin => "YOU WIN!",
                    PokerGame.RoundResult.AIWin     => "BOSS WINS",
                    PokerGame.RoundResult.Split     => "SPLIT POT",
                    _                               => ""
                };
            }

            if (roundResultCoroutine != null) StopCoroutine(roundResultCoroutine);
            roundResultCoroutine = StartCoroutine(AutoStartNextRound());
        }

        private void HandleGameEnded()
        {
            if (roundResultCoroutine != null)
            {
                StopCoroutine(roundResultCoroutine);
                roundResultCoroutine = null;
            }

            if (resultTitleText != null)
            {
                resultTitleText.text = economy.Chips <= 0          ? "BANKRUPT!" :
                                       economy.RoundTokens <= 0    ? "OUT OF TIME!" :
                                                                      "GAME OVER";
            }

            ShowPanel(resultPanel);
        }

        private void ShowAIMessage(string message)
        {
            if (aiMessageText != null)
                aiMessageText.text = $"\"{message}\"";
        }

        private void OnChipsChanged(int chips)
        {
            UpdateChipDisplay(chips);
            RefreshSliderRange();
        }

        private IEnumerator AutoStartNextRound()
        {
            yield return new WaitForSeconds(roundResultDisplayTime);

            if (roundResultText != null) roundResultText.text = "";
            ClearAllCards();
            game.StartRound();

            roundResultCoroutine = null;
        }

        private void RenderCards(Transform area, List<Card> hand)
{
    for (int i = 0; i < hand.Count && i < area.childCount; i++)
    {
        Transform slot = area.GetChild(i);

        for (int j = slot.childCount - 1; j >= 0; j--)
            DestroyImmediate(slot.GetChild(j).gameObject);

        Card card = hand[i];
        GameObject cardObj = Instantiate(cardPrefab, slot);

        string spritePath = card.faceDown ? "Cards/card_back" : card.SpriteName();
        Sprite sprite = Resources.Load<Sprite>(spritePath);

        var image = cardObj.GetComponent<Image>();
        if (image != null && sprite != null)
            image.sprite = sprite;
        else
            Debug.LogWarning($"[PokerUI] Missing sprite at: {spritePath}");

        foreach (var tmp in cardObj.GetComponentsInChildren<TextMeshProUGUI>())
            tmp.gameObject.SetActive(false);
    }
}
        private void UpdateHUD()
        {
            if (roundNumberText != null) roundNumberText.text = $"ROUND {game.RoundNumber}";
            if (potText         != null) potText.text         = $"Pot: {game.Pot}";
            if (dealerChipTotalText != null) dealerChipTotalText.text = $"Dealer Chips: {game.aiStack}";

            if (stateLabel != null)
            {
                stateLabel.text = game.State switch
                {
                    PokerGame.PokerState.PreFlop  => "PRE-FLOP",
                    PokerGame.PokerState.Flop     => "FLOP",
                    PokerGame.PokerState.Turn     => "TURN",
                    PokerGame.PokerState.River    => "RIVER",
                    PokerGame.PokerState.Showdown => "SHOWDOWN",
                    _                             => ""
                };
            }

            if (toCallText != null)
                toCallText.text = game.ToCall > 0 ? $"To call: {game.ToCall}" : "";
        }

        private void UpdateActionButtons()
        {
            bool active    = game.PlayerMustAct;
            bool hasToCall = game.ToCall > 0;

            checkButton.interactable = active && !hasToCall;
            betButton.interactable   = active && !hasToCall;
            raiseButton.interactable = active &&  hasToCall;
            callButton.interactable  = active &&  hasToCall;
            foldButton.interactable  = active;

            bool sliderActive = active && (betButton.interactable || raiseButton.interactable);
            if (betSlider    != null) betSlider.gameObject.SetActive(sliderActive);
            if (betAmountText != null) betAmountText.gameObject.SetActive(sliderActive);
        }

        private void SetActionButtonsInteractable(bool value)
        {
            checkButton.interactable = value;
            betButton.interactable   = value;
            raiseButton.interactable = value;
            callButton.interactable  = value;
            foldButton.interactable  = value;
        }

        private void RefreshSliderRange()
        {
            if (betSlider == null) return;

            int min = game.AnteAmount;
            int max = Mathf.Max(economy.Chips, min);

            betSlider.wholeNumbers = true;
            betSlider.minValue     = min;
            betSlider.maxValue     = max;
            betSlider.value        = Mathf.Clamp(betSlider.value, min, max);

            if (betAmountText != null)
                betAmountText.text = Mathf.RoundToInt(betSlider.value).ToString();
        }

        private void UpdateChipDisplay(int chips)
        {
            if (chipTotalText != null)
                chipTotalText.text = $"Chips: {chips}";
        }

        private void ClearAllCards()
        {
            ClearArea(playerCardArea);
            ClearArea(aiCardArea);
            ClearArea(communityCardArea);
        }

        private void ClearArea(Transform area)
        {
            foreach (Transform slot in area)
                foreach (Transform child in slot)
                    DestroyImmediate(child.gameObject);
        }

        private void ShowPanel(GameObject target)
        {
            if (gamePanel   != null) gamePanel.SetActive(target == gamePanel);
            if (resultPanel != null) resultPanel.SetActive(target == resultPanel);
        }

        private void OnDestroy()
        {
            if (economy != null) economy.OnChipsChanged -= OnChipsChanged;
            if (game    == null) return;

            game.OnStateChanged      -= HandleStateChanged;
            game.OnPlayerHandUpdated -= onPlayerHandUpdated;
            game.OnAIHandUpdated     -= onAIHandUpdated;
            game.OnCommunityUpdated  -= onCommunityUpdated;
            game.OnRoundComplete     -= HandleRoundComplete;
            game.OnAIMessage         -= ShowAIMessage;
            game.OnGameEnded         -= HandleGameEnded;
        }
    }
}