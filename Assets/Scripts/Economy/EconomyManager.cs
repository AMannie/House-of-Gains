using System;
using UnityEngine;
using HouseOfGains.Audio;

namespace HouseOfGains.Economy
{
    public class EconomyManager : MonoBehaviour
    {
        public static EconomyManager Instance { get; private set; }

        [Header("Current Floor Stats")]
        public int Chips = 1000;
        public int RoundTokens = 6;
        public int FloorChipThreshold = 2500;
        public int MinimumBuyIn = 50;

        [Header("Audio")]
        [SerializeField] private AudioClip tokenSpendSound;

        public event Action<int> OnChipsChanged;
        public event Action<int> OnTokensChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            transform.SetParent(null);

            DontDestroyOnLoad(gameObject);
        }

        public void AddToken()
        {
            RoundTokens++;
            OnTokensChanged?.Invoke(RoundTokens);
        }

        public int GetBuyIn() => MinimumBuyIn;

        public bool ValidateBet(int amount)
        {
            return amount >= MinimumBuyIn && amount <= Chips;
        }

        public void AddChips(int amount)
        {
            Chips += amount;
            OnChipsChanged?.Invoke(Chips);
        }

        public void RemoveChips(int amount)
        {
            Chips -= amount;
            OnChipsChanged?.Invoke(Chips);
        }

        public bool TrySpendToken()
        {
            if (RoundTokens > 0)
            {
                RoundTokens--;
                OnTokensChanged?.Invoke(RoundTokens);

                if (AudioManager.Instance != null && tokenSpendSound != null)
                {
                    AudioManager.Instance.PlaySFX(tokenSpendSound);
                }

                return true;
            }
            return false;
        }

        public bool HasMetThreshold()
        {
            return Chips >= FloorChipThreshold;
        }

        public void DeductBet(int amount)
        {
            RemoveChips(amount);
        }

        public void ApplyPayout(int amount)
        {
            AddChips(amount);
        }

        public void StartNewRun()
        {
            Chips = 1000;
            RoundTokens = 6;
            FloorChipThreshold = 2500;
            MinimumBuyIn = 50;

            OnChipsChanged?.Invoke(Chips);
            OnTokensChanged?.Invoke(RoundTokens);
        }

        public void CheckWinLossCondition()
        {
            if (Chips <= 0 || Chips < MinimumBuyIn)
            {
                GameController.Instance.TriggerGameOver("Bankrupt! You don't have enough chips for the minimum buy-in.");
            }
            else if (RoundTokens <= 0 && !HasMetThreshold())
            {
                GameController.Instance.TriggerGameOver("Out of time! You don't have enough chips to take the elevator.");
            }
        }

        public void SetupFloorRules(int floorNumber)
        {
            int tokensToAdd = 0;

            switch (floorNumber)
            {
                case 1: tokensToAdd = 6; FloorChipThreshold = 2500; MinimumBuyIn = 50; break; //2500
                case 2: tokensToAdd = 5; FloorChipThreshold = 5000; MinimumBuyIn = 100; break; //5000
                case 3: tokensToAdd = 4; FloorChipThreshold = 10000; MinimumBuyIn = 250; break; //10000
                case 4: tokensToAdd = 3; FloorChipThreshold = 25000; MinimumBuyIn = 500; break; //25000
                case 5: tokensToAdd = 0; FloorChipThreshold = 999999; MinimumBuyIn = 1000; break; //999999
            }

            if (floorNumber == 1)
            {
                RoundTokens = tokensToAdd;
            }
            else
            {
                RoundTokens += tokensToAdd;
            }

            OnTokensChanged?.Invoke(RoundTokens);
        }
    }
}