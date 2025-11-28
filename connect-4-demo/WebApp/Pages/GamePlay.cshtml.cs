using BusinessLogicLayer;
using DAL;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class GamePlay : PageModel

{
    private readonly IRepo<GameConfig> _gameConfigRepo;

    public GamePlay(IRepo<GameConfig> gameConfigRepo)
    {
        _gameConfigRepo = gameConfigRepo;
    }

    public string GameId { get; set; } = default!;
    public GameBrain GameBrain { get; set; } = default!;
    
    public void OnGet(string id, string p1Name, string p2Name, int? x)
    {
        // load the game gamestate.load
        var config = _gameConfigRepo.Load(id);
        GameBrain = new GameBrain(config, p1Name, p2Name);
        // restore state
        if (x.HasValue)
        {
            GameBrain.ProcessMove(x.Value);
            // save state
        }
        
    }
}