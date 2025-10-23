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

var menuConfig = new Menu("Tic-Tac-Toe Configurations", EMenuLevel.Second);
var configRepo = new ConfigRepoJson();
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
menuConfig.AddMenuItem("e", "Edit", () => { return "edit";});
menuConfig.AddMenuItem("c", "Create", () =>
{
    configRepo.Save(new GameConfig(){Name = "Classical"});
    return "create";
});
menuConfig.AddMenuItem("d", "Delete", () => { return "create";});





var menuLevel2 = new Menu("Configurations", EMenuLevel.Second);
menuLevel1.AddMenuItem("c", "Change game configuration", () =>
{
    menuLevel2.Run();
    return "config";
});

menuLevel2.AddMenuItem("p", "Print current configuration", () =>
{
    ConfigEditor.PrintCurrentConfiguration(currentConfig);
    Ui.Pause();
    return "p";
});

menuLevel2.AddMenuItem("bw", "Adjust board width", () =>
{
    ConfigEditor.ChangeWidth(currentConfig);
    return "w";
});

menuLevel2.AddMenuItem("bh", "Adjust board height", () =>
{
    ConfigEditor.ChangeHeight(currentConfig);
    return "l";
});

menuLevel2.AddMenuItem("w", "Change winning condition", () =>
{
    ConfigEditor.ChangeWinningCon(currentConfig);
    return "wincon";
});

menuLevel2.AddMenuItem("gm", "Change game mode", () =>
{
    ConfigEditor.ChangeGameMode(currentConfig);
    return "gamemode";
});

// menuLevel2.AddMenuItem("t", "Change game time", () =>
// {
//     ConfigEditor.ChangeTime(currentConfig);
//     return "time";
// });

menuLevel2.AddMenuItem("g", "Change game name", () =>
{
    ConfigEditor.ChangeGameName(currentConfig);
    return "name";
});



/*var menu_level2 = new Menu("Connect-4 Level2 Menu", EMenuLevel.Second);
menu_level2.AddMenuItem("a", "Level2 - Option A, returns b", () =>
{
    Console.WriteLine("Level2 - Option A was called");
    return "b";
});

var menu_level3 = new Menu("Connect-4 Level3 Menu", EMenuLevel.Deep);
menu_level3.AddMenuItem("a", "Level3 - Option A, returns m", () =>
{
    Console.WriteLine("Level3 - Option A was called");
    return "m";
});

var menu_level4 = new Menu("Connect-4 Level4 Menu", EMenuLevel.Deep);
menu_level4.AddMenuItem("a", "Level4 - Option A, returns z", () =>
{
    Console.WriteLine("Level4 - Option A was called");
    return "z";
});


menu_level1.AddMenuItem("2", "LVL1 - Go to LVL2", menu_level2.Run);
menu_level2.AddMenuItem("3", "LVL 2 - Go to LVL3", menu_level3.Run);
menu_level3.AddMenuItem("4", "LVL3 - Go to LVL4", menu_level4.Run);*/


menuLevel1.Run();



Console.WriteLine("ALL DONE!");

