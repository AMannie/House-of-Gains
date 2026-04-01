using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 1;
    private float timer = 0;
    public float heightOffset = 10;

    // --- HOUSE OF GAINS SETTINGS ---
    private int pipesSpawned = 0;
    public Logic logic;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Logic>();
        spawnPipe();
    }

    void Update()
    {
        // Stop spawning if we hit the 15 pipe limit, or if the game ends/is won
        if (pipesSpawned >= logic.maxPipes || logic.isGameOver || logic.isGameWon)
        {
            return;
        }

        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0;
        }
    }

    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);

        pipesSpawned++; // Track that we dealt a pipe
    }
}