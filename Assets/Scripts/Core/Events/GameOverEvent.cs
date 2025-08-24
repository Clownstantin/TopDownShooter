namespace Core
{
    public struct GameOverEvent : IGameEvent
    {
        public int FinalScore;
        public float SurvivalTime;
    }
}
