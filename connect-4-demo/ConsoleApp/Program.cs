// See https://aka.ms/new-console-template for more information

using System.ComponentModel.Design;
using BusinessLogicLayer;
using ConsoleApp;
using ConsoleUI;
using DAL;
using MenuSystem;

Console.WriteLine("Hello, GAME");

var currentConfig = new GameConfig();

var menuLevel1 = new Menu("Connect-4 Main Menu", EMenuLevel.First);

menuLevel1.AddMenuItem("n", "New game", () =>
{
    var controller = new GameController(currentConfig);
    controller.GameLoop();
    return "new";
});

var menuConfig = new Menu("Connect-4 Configurations", EMenuLevel.First);
var menuGames =  new Menu("Connect-4 Saved Games", EMenuLevel.First);

var configRepo = new ConfigRepoJson();
var gameRepo = new GameStateRepoJson();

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
    return "load";
});

// menuGames.AddMenuItem("e", "Edit", () =>
// {
//     ConfigEditor.PrintCurrentConfiguration(currentConfig);
//     return "edit";
// });
menuGames.AddMenuItem("s", "Save", () =>
{
    gameRepo.Save(new GameState(new GameConfig()), null);
    return "save";
});

menuGames.AddMenuItem("d", "Delete", () => { return "create";});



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


menuConfig.AddMenuItem("s", "Save", () =>
{
    configRepo.Save(new GameConfig(){Name = "Classical"},null);
    return "create";
});

menuConfig.AddMenuItem("d", "Delete", () =>
{
    Console.WriteLine("Delete configuration, type id1");
    var userInput = Console.ReadLine();
    configRepo.Delete("1");
    return "delete";
});


menuLevel1.AddMenuItem("c", "Game Configurations", menuConfig.Run);
menuLevel1.AddMenuItem("s", "Saved Games", menuGames.Run);


menuLevel1.Run();



Console.WriteLine("ALL DONE!");

