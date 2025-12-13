using BusinessLogicLayer;
using ConsoleApp;
using DAL;
using MenuSystem;

Console.WriteLine("Hello, World!");

IRepo<GameConfig> configRepo;
configRepo = new ConfigRepoJson();

GameConfig newGameConfig = new GameConfig();
GameConfig oldGameConfig = new GameConfig();

var confController = new GameConfigController(configRepo);

Menu baseMenu = new Menu("Connect-4", EMenuLevel.First);
Menu configMenu = new Menu("Configurations", EMenuLevel.Second);
Menu editConfigs = new Menu("Edit Configurations", EMenuLevel.Deep);
Menu createNewConfig = new Menu("Create New Configuration", EMenuLevel.Deep);
Menu listOfConfigs = new Menu("List of Configurations", EMenuLevel.Deep);

listOfConfigs.AddMenuItem($"2) {newGameConfig}", () =>
{
    return editConfigs.Run();
});

listOfConfigs.AddMenuItem($"1) {oldGameConfig}", () =>
{
    return editConfigs.Run();
});

configMenu.AddMenuItem("Edit a Configuration", () => { return listOfConfigs.Run(); });
configMenu.AddMenuItem("Create a New Configuration", () => { return createNewConfig.Run();});


baseMenu.AddMenuItem("Configurations", () =>
{
    return configMenu.Run();
});

baseMenu.AddMenuItem("Continue", () => { return null!; });

baseMenu.AddMenuItem("New Game", () =>
{
    var controller = new GameController(newGameConfig);
    controller.GameLoop();
    return " ";
});

baseMenu.Run();





//confController.ConfigLoop();

/*Console.WriteLine("Hello, GAME");

GameConfig currentConfig = new GameConfig();
GameConfig gameConfig = new GameConfig();

List<GameConfig> listConfigs = new List<GameConfig>(){currentConfig, gameConfig};

IRepo<GameConfig> configRepo;
configRepo = new ConfigRepoJson();

IRepo<GameState> gameStateRepo;
gameStateRepo = new GameStateRepoJson();


var menuFirst = new Menu("Main Menu", EMenuLevel.First);
var continueMenu = new Menu("Continue an already existing game", EMenuLevel.Second);

menuFirst.AddMenuItem("Continue", () =>
{
    continueMenu.Run();
});

continueMenu.AddMenuItem("List of games:", () =>
{
    Console.WriteLine("List of games:");
    var listOfGames = gameStateRepo.ListAsync();
    listOfGames.Wait();

    if (listOfGames.Result == null ||  listOfGames.Result.Count == 0)
    {
        Console.WriteLine("No games found");
    }
    else
    {
        foreach (var game in listOfGames.Result)
        {
            Console.WriteLine(game);
        }
    }
    
});// fetch already existing games

var menuConfigs = new Menu("GameConfigurations", EMenuLevel.Second);

menuFirst.AddMenuItem("New Game", () =>
{
    var controller = new GameController(currentConfig);
    controller.GameLoop();
});

var menuSecondGame  = new Menu("Start Game", EMenuLevel.Second);
// maybe like add a display... not a menu item idk
menuSecondGame.AddMenuItem("Pick a configuration", () => { });

menuConfigs.AddMenuItem("Choose a configuration", () => { });

menuFirst.AddMenuItem("Game Configurations", () =>
{
    menuConfigs.Run();
});

menuConfigs.AddMenuItem("Delete", () =>
{
    // перебрасывает на конфигурации, окрашивает delete как выбранный параметр
    // Press Enter to delete, press esc to remove selection
    foreach (var config in listConfigs)
    {
        Console.WriteLine(config);
    } // scroll through the configs
    
});

menuConfigs.AddMenuItem("Create a new configuration", () =>
{
    var controller = new GameConfigController(configRepo);
    controller.ConfigLoop();
});

menuConfigs.AddMenuItem(currentConfig.ToString(), () => { });
menuConfigs.AddMenuItem("9x5", () => { });
menuConfigs.AddMenuItem("List of configs:", () => { });



menuFirst.Run();*/