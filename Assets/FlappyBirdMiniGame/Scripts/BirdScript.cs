using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public float flapStrength;
    public Logic logic;
    public bool birdIsAlive = true;

    [Header("Death Settings")]
    public float bottomScreenLimit = -15f; // Adjust this if your bird dies too early or too late

    void Start()
    {
        gameObject.name = "YeonPoo";
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Logic>();
    }

    void Update()
    {
        // 1. Only allow jumping if the game has actually started
        if (Input.GetKeyDown(KeyCode.Space) == true && birdIsAlive == true && logic.gameHasStarted && !logic.isGameWon && !logic.isGameOver)
        {
            myRigidBody.linearVelocity = Vector2.up * flapStrength;
        }

        // 2. Check if the bird fell off the bottom of the screen
        if (transform.position.y < bottomScreenLimit && birdIsAlive && !logic.isGameWon)
        {
            Debug.Log("Bird fell off the screen!");
            KillBird();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!logic.isGameWon && birdIsAlive)
        {
            KillBird();
        }
    }

    // Created a quick helper method so we don't repeat code
    private void KillBird()
    {
        birdIsAlive = false;
        logic.gameOver();
    }
}