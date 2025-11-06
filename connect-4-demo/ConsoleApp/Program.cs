// See https://aka.ms/new-console-template for more information

using System.ComponentModel.Design;
using System.Data.Common;
using BusinessLogicLayer;
using ConsoleApp;
using ConsoleUI;
using DAL;
using MenuSystem;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Hello, GAME");

//var homeDirectory = homeDirectory + Path.DirectorySeparatorChar;

IRepo<GameConfig> configRepo;


using var dbContext = GetDbContext();

//dbContext.Database.EnsureDeleted();


configRepo = new ConfigRepoJson();
//configRep = new ConfigRepoEF(dbContext);

/// ==================================================================

var currentConfig = new GameConfig();

var menuLevel1 = new Menu("Connect-4 Main Menu", EMenuLevel.First);

menuLevel1.AddMenuItem("n", "New game", () =>
{
    var controller = new GameController(currentConfig);
    controller.GameLoop();
    return "new";
});

var menuConfig = new Menu("Connect-4 Configurations", EMenuLevel.Second);
var menuGames =  new Menu("Connect-4 Saved Games", EMenuLevel.Second);


var gameRepo = new GameStateRepoJson();
// games
menuGames.AddMenuItem("l", "Load", () =>
{
    var count = 0;
    var data = gameRepo.List();
    foreach (var gameName in data)
    {
        Console.WriteLine((count + 1) + ": " + gameName);
        count++;
    }
    Console.WriteLine("Select the game to load, 0 to skip:");
    var userInput = Console.ReadLine();
    
    if (int.TryParse(userInput, out var selectedGame))
    {
        if (selectedGame >= 0 && selectedGame < data.Count)
        {
            switch (selectedGame)
            {
                case 0:
                    return "load";
                default:
                   // gameRepo.Load(data[selectedGame - 1]);
                    break;
            }
        }
    }
    return "load";
});

menuGames.AddMenuItem("s", "Save", () =>
{
    gameRepo.Save(new GameState(new GameConfig()));
    return "save";
});

menuGames.AddMenuItem("d", "Delete", () =>
{
    var games = gameRepo.List();
    
    Console.WriteLine("Delete configuration under number or type 0 to skip: ");
    for (int i = 0; i < games.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {games[i]}");
    }
    var userInput = Console.ReadLine();
    
    if (int.TryParse(userInput, out var selectedGame))
    {
        if (selectedGame >= 0 && selectedGame < games.Count)
        {
            switch (selectedGame)
            {
                case 0:
                    return "load";
                default:
                   // gameRepo.Delete(games[selectedGame - 1]);
                    break;
            }
        }
    }
    
    return "delete";;
});



menuConfig.AddMenuItem("l", "Load", () =>
{
    var count = 0;
    var data = configRepo.List();
    foreach (var configName in data)
    {
        Console.WriteLine((count + 1) + ": " + configName);
        count++;
    }
    Console.WriteLine("Select configuration to load, 0 to skip:");
    var userInput = Console.ReadLine();
    return "load";
});

var menuEdit = new Menu("Edit Configuration", EMenuLevel.Second);

menuConfig.AddMenuItem("e", "Edit", () =>
{
    menuEdit.Run();
    return "edit";
});


menuConfig.AddMenuItem("c", "Create new configuration", () =>
{
    var config = ConfigEditor.CreateConfiguration();

    if (config == null)
    {
        Console.WriteLine("Could not create new configuration");
        return "create";
    }
    configRepo.Save(config);
    Console.WriteLine("Saved new configuration!");
    return "create";
});

menuConfig.AddMenuItem("e", "Edit", () =>
{
    var configurations = configRepo.List();
    if (configurations.Count == 0) { Console.WriteLine("No current configurations."); return ""; }

    for (int i = 0; i < configurations.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {configurations[i]}");
    }
    
    
    Console.WriteLine("Choose configuration number: ");
    var userInput = Console.ReadLine();
    
    if (!int.TryParse(userInput, out int choice) || choice < 1 || choice > configurations.Count) return "";
    
    var id = configurations[choice - 1];
    
    var cfg = configRepo.Load(id);

    Console.WriteLine($"New name [{cfg.Name}]: ");
    var newName = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(newName)) cfg.Name = newName;

    Console.Write($"New width [{cfg.BoardWidth}]: ");
    if (int.TryParse(Console.ReadLine(), out int newWidth)) cfg.BoardWidth = newWidth;

    Console.Write($"New height [{cfg.BoardHeight}]: ");
    if (int.TryParse(Console.ReadLine(), out int newHeight)) cfg.BoardHeight = newHeight;

    Console.Write($"New win condition [{cfg.WinCondition}]: ");
    if (int.TryParse(Console.ReadLine(), out int newWin)) cfg.WinCondition = newWin;

    configRepo.Save(cfg);
    Console.WriteLine("Configuration updated!");
    return "edit";
});

menuConfig.AddMenuItem("d", "Delete", () =>
{
    var configurations = configRepo.List();
    for (int i = 0; i < configurations.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {configurations[i]}");
    }
    Console.WriteLine("Delete configuration under number: ");
    var userInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(userInput))
    {
        configRepo.Delete(userInput);
    }
    return "delete";
});


menuLevel1.AddMenuItem("c", "Game Configurations", menuConfig.Run);
menuLevel1.AddMenuItem("s", "Saved Games", menuGames.Run);


menuLevel1.Run();



Console.WriteLine("ALL DONE!");


AppDbContext GetDbContext()
{
    // ========================= DB STUFF ========================
    var homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    homeDirectory = homeDirectory + Path.DirectorySeparatorChar;


    var connectionString = $"Data Source={homeDirectory}app.db";

    var contextOptions = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlite(connectionString)
        .EnableDetailedErrors()
        .EnableSensitiveDataLogging()

        .Options;

    var dbContext = new AppDbContext(contextOptions);
    
    dbContext.Database.Migrate();
    
    return dbContext;
}



