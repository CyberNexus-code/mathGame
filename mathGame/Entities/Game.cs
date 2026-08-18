using Spectre.Console;

namespace Entities;

public class Game
{
    public int Score {get; private set;}

    private readonly Operation _operation;
    private readonly GameSettings _gameSettings;

    public Game(Operation operation, DifficultyLevel difficultyLevel)
    {
        _operation = operation;
        _gameSettings = new GameSettings(difficultyLevel);
    }

    public GameResult Start()
    {
        int questionCount = 0;
        AnsiConsole.MarkupLine($"[green]Game Started![/]");

        var rand = new Random();

        while(questionCount < _gameSettings.QuestionCount)
        {
            Console.Clear();
            AnsiConsole.Markup($"================== \nScore: {Score} \n==================\n");
            AskQuestion(rand);
            questionCount++;
        }

        Console.Clear();
        AnsiConsole.MarkupLine($"You got {Score}/{_gameSettings.QuestionCount} questions correct! \n"
        + "Press any key to return to the Main menu...");
        Console.ReadLine();

        return new GameResult(Score, _operation, _gameSettings.DifficultyLevel);
    }

   

    public void AskQuestion(Random rand)
    {
       
        var question = new MathQuestion(_operation, rand, _gameSettings);

        int a = question.FirstNumber;
        int b = question.SecondNumber;
        string symbol = question.Symbol;

        var answer = AnsiConsole
                    .Ask<int>("What is the solution to this math problem?"
                                + $"\n{a} {symbol} {b} =");

        var calculatedAnswer = question.Answer;

        if(answer == calculatedAnswer)
        {
            Score++;
            AnsiConsole.MarkupLine($"That is correct! {a} {symbol} {b} = [green]{calculatedAnswer}[/] \n Press any key to continue...");
            Console.ReadKey();
        }
        else
        {
            AnsiConsole.MarkupLine($"That is incorrect! {a} {symbol} {b} = {calculatedAnswer} \n Press any key to continue...");
            Console.ReadKey();
        }
    }

}

