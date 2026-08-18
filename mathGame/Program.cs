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
        var table = new Table().AddColumn("Difficulty").AddColumn("Operation").AddColumn("Score");

        gameResults.ForEach(x => table.AddRow($"{x._difficultyLevel}",$"{x._operation}",$"{x._score}"));

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine("Press any key to continue...");
        Console.ReadKey();
    }
    else 
    {
        var option = AnsiConsole.Prompt(
        new SelectionPrompt<Operation>().Title("==================\nMath Game").AddChoices(Enum.GetValues<Operation>())
        );

        var difficulty = AnsiConsole.Prompt(new SelectionPrompt<DifficultyLevel>().Title("Please select your desired level of difficulty").AddChoices(Enum.GetValues<DifficultyLevel>()));

        var game = new Game(option, difficulty);

        gameResults.Add(game.Start());
    }


}


