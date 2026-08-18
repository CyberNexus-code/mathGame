public class GameResult
{
    public readonly int _score;
    public readonly Operation _operation;
    public readonly DifficultyLevel _difficultyLevel;
    public GameResult(int score, Operation operation, DifficultyLevel difficultyLevel)
    {
        _score = score;
        _operation = operation;
        _difficultyLevel = difficultyLevel;
    }

}