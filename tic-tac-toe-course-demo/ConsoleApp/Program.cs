// See https://aka.ms/new-console-template for more information

using System.ComponentModel.Design;
using MenuSystem;

Console.WriteLine("Hello, GAME");



var menu_level1 = new Menu("Tic-Tac-Toe Main Menu", EMenuLevel.First);
menu_level1.AddMenuItem("a", "New game", () =>
{
  
    return "";
});

var menu_level2 = new Menu("Tic-Tac-Toe Level1 Menu", EMenuLevel.First);
menu_level2.AddMenuItem("a", "Level1 - Option A, returns b", () =>
{
    Console.WriteLine("Level1 - Option A was called");
    return "b";
});

var menu_level3 = new Menu("Tic-Tac-Toe Level2 Menu", EMenuLevel.Deep);
menu_level3.AddMenuItem("a", "Level2 - Option A, returns m", () =>
{
    Console.WriteLine("Level2 - Option A was called");
    return "m";
});

var menu_level4 = new Menu("Tic-Tac-Toe Level3 Menu", EMenuLevel.Deep);
menu_level4.AddMenuItem("a", "Level3 - Option A, returns z", () =>
{
    Console.WriteLine("Level3 - Option A was called");
    return "z";
});


menu_level1.AddMenuItem("1", "Level0 - Go to level1", menu_level2.Run);
menu_level2.AddMenuItem("2", "Level1 - Go to level2", menu_level3.Run);
menu_level3.AddMenuItem("3", "Level2 - Go to level3", menu_level4.Run);


menu_level1.Run();

Console.WriteLine("We are DONE.......");





menu_level1.Run();

Console.WriteLine("ALL DONE!");

