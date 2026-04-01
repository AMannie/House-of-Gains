using HouseOfGains.Economy;
using HouseOfGains.UI;
using HouseOfGains.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-1)]
public class SpaceInvadersManager : MonoBehaviour
{
    public static SpaceInvadersManager Instance { get; private set; }

    [Header("Game Objects")]
    [SerializeField] private SpaceInvadersUI uiController;
    [SerializeField] private GameObject gameplayObjects;

    [Header("Original UI")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text livesText;

    [Header("Gambling Logic")]
    public int pointsPerChip = 10;
    private int activeBetAmount = 0;

    private Player player;
    private Invaders invaders;
    private Bunker[] bunkers;

    public int score { get; private set; } = 0;
    public int lives { get; private set; } = 1;

    private void Awake()
    {
        if (Instance != null) { DestroyImmediate(gameObject); }
        else { Instance = this; }
    }

    private void Start()
    {
        player = FindObjectOfType<Player>(true);
        invaders = FindObjectOfType<Invaders>(true);
        bunkers = FindObjectsOfType<Bunker>(true);

        gameplayObjects.SetActive(false);

        if (EconomyManager.Instance == null)
        {
            Debug.LogError("CRITICAL: EconomyManager.Instance is NULL! The Betting UI cannot start.");
            return;
        }

        uiController.Initialise(this, EconomyManager.Instance);
    }

    public void StartGameWithBet(int betAmount)
    {
        activeBetAmount = betAmount;

        gameplayObjects.SetActive(true);

        SetScore(0);
        SetLives(1);
        NewRound();
    }

    private void NewRound()
    {
        invaders.ResetInvaders();
        invaders.gameObject.SetActive(true);

        for (int i = 0; i < bunkers.Length; i++) { bunkers[i].ResetBunker(); }
        Respawn();
    }

    private void Respawn()
    {
        Vector3 position = player.transform.position;
        position.x = 0f;
        player.transform.position = position;
        player.gameObject.SetActive(true);
    }

    private void GameOver(bool victory)
    {
        invaders.gameObject.SetActive(false);
        player.gameObject.SetActive(false);

        int baseChipsWon = score / pointsPerChip;

        float betMultiplier = (float)activeBetAmount / (float)EconomyManager.Instance.MinimumBuyIn;

        int finalPayout = Mathf.RoundToInt(baseChipsWon * betMultiplier);

        uiController.ShowResultScreen(victory, finalPayout);
    }

    private void SetScore(int score)
    {
        this.score = score;
        if (scoreText != null) scoreText.text = score.ToString().PadLeft(4, '0');
    }

    private void SetLives(int lives)
    {
        this.lives = Mathf.Max(lives, 0);
        if (livesText != null) livesText.text = this.lives.ToString();
    }

    public void OnPlayerKilled(Player player)
    {
        SetLives(lives - 1);
        player.gameObject.SetActive(false);

        if (lives > 0) { Invoke(nameof(NewRound), 1f); }
        else { GameOver(false); } // Defeat
    }

    public void OnInvaderKilled(Invader invader)
    {
        invader.gameObject.SetActive(false);
        SetScore(score + invader.score);

        if (invaders.GetAliveCount() == 0)
        {
            GameOver(true);
        }
    }

    public void OnMysteryShipKilled(MysteryShip mysteryShip)
    {
        SetScore(score + mysteryShip.score);
    }

    public void OnBoundaryReached()
    {
        if (invaders.gameObject.activeSelf)
        {
            invaders.gameObject.SetActive(false);
            OnPlayerKilled(player);
        }
    }


    public void ExitArcade()
    {
       
        SceneManager.LoadScene("Floor1");
    }
}