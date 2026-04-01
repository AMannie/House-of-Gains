namespace HouseOfGains.MiniGames
{

    public interface IMiniGame
    {
        void InitialiseGame();
        void PlaceBet(int amount);
        void ExecuteRound();
        void ResolveOutcome();
        int  GetPayout();
        void EndGame();
    }
}
