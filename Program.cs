using Entities;
using Spectre.Console;

List<GameResult> gameResults = new();

while (true)
{

    Console.Clear();

    var choice = AnsiConsole.Prompt( new SelectionPrompt<string>().Title("==================\nMath Game").AddChoices("Start Game","View Scores", "Exit"));


    if(choice == "Exit")
    {
        return;
    }else if(choice == "View Scores")
    {
        var table = new Table().AddColumn("Operation").AddColumn("Score");

        gameResults.ForEach(x => table.AddRow($"{x.Operation}",$"{x.Score}"));

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine("Press any key to continue...");
        Console.ReadKey();
    }
    else 
    {
        var option = AnsiConsole.Prompt(
        new SelectionPrompt<Operation>().Title("==================\nMath Game").AddChoices(Enum.GetValues<Operation>())
        );

        var game = new Game(option);

        gameResults.Add(game.Start());

        gameResults.ForEach(x => Console.WriteLine($"Score: {x.Score}, Operation: {x.Operation}"));
        Console.ReadKey();
    }


}


