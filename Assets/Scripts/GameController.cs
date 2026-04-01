using UnityEngine;
using HouseOfGains.Economy;
using UnityEngine.SceneManagement;


public class GameController : MonoBehaviour
{
    [Header("UI Prefabs")]
    [SerializeField] private GameObject gameOverUIPrefab;
    [SerializeField] private GameObject gameWinUIPrefab;
    public static GameController Instance { get; private set; }

    [Header("References")]
    [SerializeField] private PlayerController playerController;

    private bool hasSeenFloor1Tutorial;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject); return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    public void TogglePlayerVisibility(bool visible)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            SpriteRenderer sr = player.GetComponentInChildren<SpriteRenderer>();
            if (sr != null) sr.enabled = visible;
        }
    }
    public void StartNewRun()
    {
        Debug.Log("[GameController] New run started.");
       
        hasSeenFloor1Tutorial = false;
        LoadSceneByName("Floor1");
        SetPlayerCanMove(true);
        TogglePlayerVisibility(true);
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.StartNewRun();
        }

    }
    public void LoadSceneByName(string sceneName)
    {
        Debug.Log($"Loading Scene {sceneName}");

        SceneManager.LoadScene(sceneName);
    }

    public void LoadNextFloor()
    {
        string currentSceneName = SceneManager.GetActiveScene().name.ToLower().Replace(" ", "");

        if (currentSceneName == "floor3")
        {
            SceneManager.LoadScene("BossFightScene");
            return;
        }

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
    }


    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("OnSceneLoaded : Start");
        GameObject player = GameObject.FindGameObjectWithTag("Player");
       
        Transform playerObj = transform.Find("Player");
        Transform camBounds = transform.Find("CameraBounds");
        HouseOfGains.UI.PlayerHUD playerHud = FindObjectOfType<HouseOfGains.UI.PlayerHUD>();

        
        if (scene.name.StartsWith("Floor"))
        {
            
            if (playerObj != null) playerObj.gameObject.SetActive(true);
            if (camBounds != null) camBounds.gameObject.SetActive(true);

            SetPlayerCanMove(true);

            GameObject spawnPoint = GameObject.FindGameObjectWithTag("SpawnPoint");
            if (spawnPoint != null && playerObj != null)
            {
                playerObj.position = spawnPoint.transform.position;
            }

           
            if (playerHud != null) playerHud.gameObject.SetActive(true);

            if (scene.name == "Floor1")
            {
                if (hasSeenFloor1Tutorial)
                {
                    HideFloor1Tutorial();
                }
                else
                {
                    hasSeenFloor1Tutorial = true;
                }
            }

            if (int.TryParse(scene.name.Replace("Floor", ""), out int floorNumber))
                if (EconomyManager.Instance != null)
                {
                    EconomyManager.Instance.SetupFloorRules(floorNumber);
                }
        }
        else 
        {
            
            if (playerObj != null) playerObj.gameObject.SetActive(false);
            if (camBounds != null) camBounds.gameObject.SetActive(false);

            SetPlayerCanMove(false);

            if (scene.name == "StartScreen")
            {
                if (HouseOfGains.Audio.AudioManager.Instance != null)
                {
                    HouseOfGains.Audio.AudioManager.Instance.PlayDefaultBGM();
                }
            }

            if (playerHud != null) playerHud.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void HideFloor1Tutorial()
    {
        var tutorials = FindObjectsOfType<HouseOfGains.UI.TutorialUI>();
        foreach (var tutorial in tutorials)
        {
            if (tutorial != null)
                tutorial.gameObject.SetActive(false);
        }
    }

    public void SetPlayerCanMove(bool canMove)
    {
        if (playerController != null)
        {
            playerController.enabled = canMove;

            if (!canMove)
            {
                playerController.HaltMovement();
            }
        }
    }


    public void TriggerGameOver(string reason)
    {
        Debug.Log($"[GAME OVER] {reason}");

        
        SetPlayerCanMove(false);

       
        if (gameOverUIPrefab != null)
        {
            GameObject gameOverScreen = Instantiate(gameOverUIPrefab);

            var uiScript = gameOverScreen.GetComponent<HouseOfGains.UI.GameOverUI>();
            if (uiScript != null)
            {
                uiScript.Setup(reason);
            }
        }

    }

    public void TriggerGameWin(string reason)
    {
        Debug.Log($"[GAME WIN] {reason}");
        SetPlayerCanMove(false);

        if (gameWinUIPrefab != null)
        {
            GameObject gameWinScreen = Instantiate(gameWinUIPrefab);
            var uiScript = gameWinScreen.GetComponent<HouseOfGains.UI.GameWinUI>();
            if (uiScript != null)
            {
                int finalScore = EconomyManager.Instance != null ? EconomyManager.Instance.Chips : 0;
                uiScript.Setup(reason, finalScore);
            }
        }
    }

}