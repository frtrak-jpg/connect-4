using BusinessLogicLayer;
using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class IndexModel : PageModel
{
    private readonly IRepo<GameConfig> _gameConfigRepo;

    public IndexModel(IRepo<GameConfig> gameConfigRepo)
    {
        _gameConfigRepo = gameConfigRepo;
    }
    // it would be more useful to fetch game states, we need to fetch saved games
       
    public List<(string id, string description)> GameConfigList { get; set; } = default!;
    public async Task OnGetAsync()
    {
        GameConfigList = await _gameConfigRepo.ListAsync();
    }
}