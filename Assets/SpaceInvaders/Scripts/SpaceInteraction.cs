using UnityEngine;
using UnityEngine.SceneManagement;
using HouseOfGains.Economy;
using HouseOfGains.World;

public class SpaceInteraction : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private GameObject interactPrompt;
    [SerializeField] private string spaceInvadersSceneName = "Space Invaders";

    [Header("Casino Costs")]
    public int requiredTokens = 1;
    public int minimumBetChips = 50;

    public float interactRange = 3f;
    private Transform playerTransform;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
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
        bool inRange = dist <= interactRange;

        if (interactPrompt != null) interactPrompt.SetActive(inRange);

        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            if (EconomyManager.Instance.Chips >= minimumBetChips)
            {
                if (EconomyManager.Instance.TrySpendToken())
                {
                    if (interactPrompt != null) interactPrompt.SetActive(false);
                    SceneManager.LoadScene("Space Invaders");
                }
                else { Debug.Log("[Arcade] Not enough Tokens to play!"); }
            }
            else { Debug.Log($"[Arcade] Not enough Chips! Minimum bet is {minimumBetChips}"); }
        }
    }
}