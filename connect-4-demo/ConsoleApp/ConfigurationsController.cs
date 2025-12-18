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
        var listMenu = MenuBuilder.BuildListMenuStatic(list, "Saved Configurations", EMenuLevel.Second);

        var res = listMenu.Run();
        if (res == null) return new MenuResult(EMenuAction.Back);

        if (res.Action is EMenuAction.Exit or EMenuAction.MainMenu or EMenuAction.Back)
            return res;

        return new MenuResult(EMenuAction.Back);
    }
}