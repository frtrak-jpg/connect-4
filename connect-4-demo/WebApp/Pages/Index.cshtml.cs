using BusinessLogicLayer;
using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class IndexModel : PageModel
{
    private readonly IRepoGameState<GameState> _stateRepo;

    public IndexModel(IRepoGameState<GameState> stateRepo)
    {
        _stateRepo = stateRepo;
    }

    public void OnGet()
    {
        
    }

}