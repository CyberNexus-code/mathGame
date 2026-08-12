public class GameResult
{
    public int Score {get; private set;}
    public Operation Operation {get; private set;}
    public GameResult(int score, Operation operation)
    {
        Score = score;
        Operation = operation;
    }

}