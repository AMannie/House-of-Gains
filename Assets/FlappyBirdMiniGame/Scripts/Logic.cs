using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using HouseOfGains.Economy;

public class Logic : MonoBehaviour
{
    public int pScore;
    public Text score;
    public GameObject gameOverScreen;

    [Header("UI Screens")]
    public GameObject startScreen;
    public TMP_InputField betInputField;
    public TextMeshProUGUI errorMessageText;
    public TextMeshProUGUI outcomeMessageText;

    [Header("Economy UI")]
    public TextMeshProUGUI chipsDisplay;
    public TextMeshProUGUI tokensDisplay;

    [Header("Casino Settings")]
    public int maxPipes = 15;
    public int minBetAmount = 50;
    public int currentBetAmount = 0;
    public int currentPayout = 0;
    public bool isGameWon = false;
    public bool isGameOver = false;
    public bool gameHasStarted = false;

    void Start()
    {
        Time.timeScale = 0f;
        startScreen.SetActive(true);
        gameOverScreen.SetActive(false);

        if (errorMessageText != null) errorMessageText.text = "";


        if (EconomyManager.Instance != null)
        {
            UpdateChips(EconomyManager.Instance.Chips);
            UpdateTokens(EconomyManager.Instance.RoundTokens);

            EconomyManager.Instance.OnChipsChanged += UpdateChips;
            EconomyManager.Instance.OnTokensChanged += UpdateTokens;
        }
    }

    private void OnDestroy()
    {

        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.OnChipsChanged -= UpdateChips;
            EconomyManager.Instance.OnTokensChanged -= UpdateTokens;
        }
    }

    private void UpdateChips(int amount)
    {
        if (chipsDisplay != null) chipsDisplay.text = $"Chips: {amount}";
    }

    private void UpdateTokens(int amount)
    {
        if (tokensDisplay != null) tokensDisplay.text = $"Tokens: {amount}";
    }

    public void StartGame()
    {
        if (betInputField != null && int.TryParse(betInputField.text, out int parsedBet))
        {
            if (parsedBet >= minBetAmount)
            {
                if (EconomyManager.Instance.Chips >= parsedBet)
                {
                    EconomyManager.Instance.RemoveChips(parsedBet);
                    currentBetAmount = parsedBet;
                    gameHasStarted = true;
                    startScreen.SetActive(false);
                    Time.timeScale = 1f;
                }
                else
                {
                    if (errorMessageText != null) errorMessageText.text = "You don't have enough chips!";
                }
            }
            else
            {
                if (errorMessageText != null) errorMessageText.text = $"Minimum bet is {minBetAmount} chips!";
            }
        }
        else
        {
            if (errorMessageText != null) errorMessageText.text = "Please enter a valid whole number!";
        }
    }

    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd)
    {
        if (isGameOver || isGameWon) return;

        pScore = pScore + scoreToAdd;
        score.text = pScore.ToString();

        CalculatePayout();

        if (pScore >= maxPipes)
        {
            GameWon();
        }
    }

    private void CalculatePayout()
    {
        float completionPercentage = (float)pScore / maxPipes;

        if (completionPercentage >= 1.0f)
        {
            currentPayout = currentBetAmount * 2;
        }
        else if (completionPercentage >= 0.75f)
        {
            currentPayout = Mathf.RoundToInt(currentBetAmount * 1.5f);
        }
        else if (completionPercentage >= 0.5f)
        {
            currentPayout = currentBetAmount;
        }   
        else if (completionPercentage >= 0.25f)
        {
            currentPayout = Mathf.RoundToInt(currentBetAmount * 0.5f);
        }
        else
            currentPayout = 0;
    }

    public void RestartGame()
    {
        if (EconomyManager.Instance.TrySpendToken())
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            Time.timeScale = 1f;
            string returnScene = PlayerPrefs.GetString("LastCasinoFloor", "Floor1");
            SceneManager.LoadScene(returnScene);
        }
    }

    public void gameOver()
    {
        if (isGameWon) return;

        isGameOver = true;
        gameOverScreen.SetActive(true);

        ProcessFinalPayout();

       
        if (outcomeMessageText != null)
        {
            if (currentPayout == 0)
                outcomeMessageText.text = $"HOUSE WINS!\nYou lost {currentBetAmount} chips.";
            else if (currentPayout == currentBetAmount)
                outcomeMessageText.text = $"CHECKPOINT REACHED!\nYou broke even and kept your {currentBetAmount} chips.";
        }
    }

    public void GameWon()
    {
        isGameWon = true;
        gameOverScreen.SetActive(true);

        ProcessFinalPayout();

        if (outcomeMessageText != null)
        {
            outcomeMessageText.text = $"JACKPOT!\nYou cleared the table and won {currentPayout} chips!";
        }
    }

    private void ProcessFinalPayout()
    {
        if (currentPayout > 0)
        {
            EconomyManager.Instance.AddChips(currentPayout);
        }
        EconomyManager.Instance.CheckWinLossCondition();
    }

    public void ExitToCasino()
    {
        Time.timeScale = 1f;
        if (!gameHasStarted && EconomyManager.Instance != null)
        {
            EconomyManager.Instance.AddToken();
        }
        string returnScene = PlayerPrefs.GetString("LastCasinoFloor", "Floor1");
        SceneManager.LoadScene(returnScene);
    }
}