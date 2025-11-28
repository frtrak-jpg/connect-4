using BusinessLogicLayer;
using DAL;

namespace ConsoleApp;

public class GameConfigController
{
    // private GameConfig GameConfig { get; set; }

    private int selectedIndexItem;
    private int selectedIndexOption;
    private readonly IRepo<GameConfig> _gameConfRepo;
    public GameConfigController(IRepo<GameConfig> gameConfigRepository)
    {
        _gameConfRepo = gameConfigRepository;
    }
    
    // call the menu system item, send to the controller
    // display the current configurations
    // pick one, display it, and let the user change the settings
    // then display a save button, delete button
    // Do you want to save? 
    // yes
    // no

    public List<(string id, string description)> GetAllConfigs()
        => _gameConfRepo.List();

    public GameConfig GetConfig(string id)
        => _gameConfRepo.Load(id);
    
    public string SaveConfig(GameConfig config)
        => _gameConfRepo.Save(config);
    
    public void DeleteConfig(string id)
        => _gameConfRepo.Delete(id);

    public void ConfigLoop()
    {
        foreach (var config in _gameConfRepo.List())
        {
            Console.WriteLine(config.description);
        }
        
        Console.WriteLine("");
        
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        ConsoleKey pressedKey = keyInfo.Key;
        
        if (pressedKey == ConsoleKey.RightArrow)
        {
            // redraw, new value
        }
        
        
    }
}