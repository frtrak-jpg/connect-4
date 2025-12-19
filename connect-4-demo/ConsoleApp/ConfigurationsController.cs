using BusinessLogicLayer;
using DAL;
using MenuSystem;

namespace ConsoleApp;

public class ConfigurationsController
{
    private readonly IRepoGameConfig<GameConfig> _repo;

    public ConfigurationsController(IRepoGameConfig<GameConfig> repo)
    {
        _repo = repo;
    }

    public MenuResult? Run()
    {
        var list = _repo.ListAsync().Result;
        var menu = new Menu("Saved  Configuration", EMenuLevel.Second);
        var listMenu = MenuBuilder.BuildListMenuStatic(list, menu, "No saved configuration");

        var res = listMenu.Run();
        if (res == null) return new MenuResult(EMenuAction.Back);
        
        return res;
    }
    
    public Menu BuildConfigDetailsMenu(GameConfig config)
    {
        var menu = new Menu("Configuration Details", EMenuLevel.Deep);
        
        menu.AddMenuItem($"Win Condition: {config.WinCondition}", () => new MenuResult(EMenuAction.None));
        menu.AddMenuItem($"Board Height: {config.BoardHeight}", () => new MenuResult(EMenuAction.None));
        menu.AddMenuItem($"Board Width: {config.BoardWidth}", () => new MenuResult(EMenuAction.None));
        menu.AddMenuItem($"Configuration Name: {config.Name}", () => new MenuResult(EMenuAction.None));
        
        return menu;
    }

}