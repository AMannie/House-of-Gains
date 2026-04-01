using UnityEngine;
using HouseOfGains.MiniGames;

public class FlappyBirdGame : BaseMiniGame
{
    [Header("Flappy Components")]
    [SerializeField] private Logic logicScript;
    [SerializeField] private PipeSpawner pipeSpawner;
    [SerializeField] private BirdScript bird;

    [Header("Economy Settings")]
    public int chipsPerPipe = 5;

    protected override void OnInitialise()
    {
        pipeSpawner.gameObject.SetActive(false);
        bird.gameObject.SetActive(false);
    }

    protected override void OnBetPlaced(int amount)
    {
        pipeSpawner.gameObject.SetActive(true);
        bird.gameObject.SetActive(true);
        //bird.ResetBird(); 
    }

    protected override void OnExecuteRound()
    {
    }

    protected override void OnResolveOutcome()
    {
        pendingPayout = logicScript.pScore * chipsPerPipe;

        NotifyPayout(pendingPayout, pendingPayout > 0);
        
        EndGame();
    }

    protected override void OnEnd()
    {
        pipeSpawner.gameObject.SetActive(false);
        bird.gameObject.SetActive(false);
    }

    public void TriggerGameOver()
    {
        ResolveOutcome();
    }
}