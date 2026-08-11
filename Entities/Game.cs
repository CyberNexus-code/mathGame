using Spectre.Console;

namespace Entities;

public class Game
{
    public int Score {get; private set;}

    private readonly Operation _operation;

    public Game(Operation operation)
    {
        _operation = operation;
    }

    public GameResult Start()
    {
        int questionCount = 0;
        AnsiConsole.MarkupLine($"[green]Game Started![/]");

        var rand = new Random();

        while(questionCount < 5)
        {
            Console.Clear();
            AnsiConsole.Markup($"================== \nScore: {Score} \n==================\n");
            AskQuestion(rand);
            questionCount++;
        }

        Console.Clear();
        AnsiConsole.MarkupLine($"You got {Score}/5 questions correct! \n"
        + "Press any key to return to the Main menu...");
        Console.ReadLine();

        return new GameResult(Score, _operation);
    }

    public int CalculateAnswer(int a, int b)
    {

        return _operation switch{
            Operation.Addition => a + b,
            Operation.Subtraction => a - b,
            Operation.Multiplication => a * b,
            Operation.Division => a / b,
            _=> throw new ArgumentOutOfRangeException()
        };

    }

    public void AskQuestion(Random rand)
    {

        var a = rand.Next(1, 100);
        var b = rand.Next(1, 100);

        while(_operation == Operation.Division && a % b != 0)
        {
            a = rand.Next(1, 100);
            b = rand.Next(1, 100);
        }

        string symbol = _operation switch
        {
            Operation.Addition => "+",
            Operation.Subtraction => "-",
            Operation.Multiplication => "*",
            Operation.Division => "/",
            _=> throw new ArgumentOutOfRangeException()
        };

        var answer = AnsiConsole
                    .Ask<int>("What is the solution to this math problem?"
                                + $"\n{a} {symbol} {b} =");

        var calculatedAnswer = CalculateAnswer(a, b);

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

