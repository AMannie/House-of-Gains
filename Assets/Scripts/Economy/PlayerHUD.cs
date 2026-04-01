using UnityEngine;
using TMPro;
using HouseOfGains.Economy;

namespace HouseOfGains.UI
{
    public class PlayerHUD : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private TextMeshProUGUI chipsText;
        [SerializeField] private TextMeshProUGUI tokensText;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.OnChipsChanged += UpdateChipsDisplay;
                EconomyManager.Instance.OnTokensChanged += UpdateTokensDisplay;

                UpdateChipsDisplay(EconomyManager.Instance.Chips);
                UpdateTokensDisplay(EconomyManager.Instance.RoundTokens);
            }
        }

        private void UpdateChipsDisplay(int newAmount)
        {
            if (chipsText != null) chipsText.text = $"Chips: {newAmount}";
        }

        private void UpdateTokensDisplay(int newAmount)
        {
            if (tokensText != null) tokensText.text = $"{newAmount}";
        }

        private void OnDestroy()
        {
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.OnChipsChanged -= UpdateChipsDisplay;
                EconomyManager.Instance.OnTokensChanged -= UpdateTokensDisplay;
            }
        }
    }
}