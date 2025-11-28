using BusinessLogicLayer;
using ConsoleApp;
using MenuSystem;

Console.WriteLine("Hello, GAME");
GameConfig currentConfig = new GameConfig();
var menuFirst = new Menu("TestMenu", EMenuLevel.First);
var menuSecond = new Menu("GameConf", EMenuLevel.Second);
menuFirst.AddMenuItem("New Game", () =>
{
    var controller = new GameController(currentConfig);
    controller.GameLoop();
});

menuFirst.AddMenuItem("Check Game Configurations", () => 
    menuSecond.Run());

menuSecond.AddMenuItem($"Last game played {DateTime.Now}", () => { });

Console.WriteLine(menuFirst.Run());