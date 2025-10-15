// See https://aka.ms/new-console-template for more information

using System.ComponentModel.Design;
using ConsoleApp;
using MenuSystem;

Console.WriteLine("Hello, GAME");



var menu_level1 = new Menu("Connect-4 Main Menu", EMenuLevel.First);
menu_level1.AddMenuItem("n", "New game", () =>
{
    var controller = new GameController();
    controller.GameLoop();
    return "new";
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


menu_level1.Run();

Console.WriteLine("ALL DONE!");

