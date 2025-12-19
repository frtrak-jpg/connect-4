using BusinessLogicLayer;
using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Pages.Game;

public class NewGameModel : PageModel
{
    private readonly IRepoGameConfig<GameConfig> _configRepo;
    private readonly IRepoGameState<GameState> _stateRepo;
    private readonly AppDbContext _dbContext;
    private readonly  MultiplayerSessionRepoEf _multiplayerSessionRepoEf;

    public NewGameModel(IRepoGameConfig<GameConfig> configRepo, IRepoGameState<GameState> stateRepo,
        AppDbContext dbContext, MultiplayerSessionRepoEf multiRepoEf)
    {
        _configRepo = configRepo;
        _stateRepo = stateRepo;
        _dbContext = dbContext;
        _multiplayerSessionRepoEf = multiRepoEf;
    }
    
    public List<SelectListItem> ConfigOptions { get; set; } = new();
    [BindProperty] public bool UsePresetConfig { get; set; } = true;

    [BindProperty] public int BoardWidth { get; set; } = 7;
    [BindProperty] public int BoardHeight { get; set; } = 6;
    [BindProperty] public int WinCondition { get; set; } = 4;
    
    public bool HasConfigs => ConfigOptions.Count > 0;
    
    [BindProperty] public string? SelectedConfigId { get; set; }
    
    [BindProperty] public string Mode { get; set; } = "HvH";

    [BindProperty] public string Player1Name { get; set; } = "Player 1";
    [BindProperty] public string Player2Name { get; set; } = "Player 2";

    public string? ErrorMessage { get; set; }

    public async Task OnGet()
    {
        await LoadConfigOptions();
        
        if (HasConfigs)
        {
            SelectedConfigId ??= ConfigOptions[0].Value;
            
            var cfg = await _configRepo.LoadAsync(SelectedConfigId!);
            BoardWidth = cfg.BoardWidth;
            BoardHeight = cfg.BoardHeight;
            WinCondition = cfg.WinCondition;
        }
        else
        {
            UsePresetConfig = false;
        }

        
        if (string.IsNullOrWhiteSpace(SelectedConfigId) && ConfigOptions.Count > 0)
        {
            SelectedConfigId = ConfigOptions[0].Value;
        }
    }

    public async Task<IActionResult> OnPost()
    {
        await LoadConfigOptions();
       
        if (UsePresetConfig)
        {
            if (!HasConfigs)
            {
                UsePresetConfig = false;
                return Page();
            }

            SelectedConfigId ??= ConfigOptions[0].Value;

            var cfg = await _configRepo.LoadAsync(SelectedConfigId!);
            BoardWidth = cfg.BoardWidth;
            BoardHeight = cfg.BoardHeight;
            WinCondition = cfg.WinCondition;
        }
        else
        {
            var maxWin = Math.Min(BoardWidth, BoardHeight);
            if (WinCondition > maxWin) WinCondition = maxWin;
            if (WinCondition < 3) WinCondition = 3;
        }

        return Page();
    }
    

    public async Task<IActionResult> OnPostStart() {
    await LoadConfigOptions();
    
    Player1Name = (Player1Name ?? "").Trim();
    Player2Name = (Player2Name ?? "").Trim();

    if (Player1Name.Length == 0) Player1Name = "Player 1";
    if (Player2Name.Length == 0) Player2Name = "Player 2";


    if (Mode == "HvH" && string.Equals(Player1Name, Player2Name, StringComparison.OrdinalIgnoreCase))
    {
        ErrorMessage = "Player names cannot be the same.";
        return Page();
    }
    
    GameConfig config;

    if (UsePresetConfig)
    {
        if (ConfigOptions.Count == 0)
        {
            ErrorMessage = "No configurations found. Switch to Manual mode.";
            return Page();
        }

        if (string.IsNullOrWhiteSpace(SelectedConfigId))
        {
            ErrorMessage = "Please select a configuration.";
            return Page();
        }

        config = await _configRepo.LoadAsync(SelectedConfigId);
        
        BoardWidth = config.BoardWidth;
        BoardHeight = config.BoardHeight;
        WinCondition = config.WinCondition;
    }
    else
    {
        if (BoardWidth < 5 || BoardWidth > 10 || BoardHeight < 5 || BoardHeight > 10)
        {
            ErrorMessage = "Board size must be between 5 and 10.";
            return Page();
        }

        var maxWin = Math.Min(BoardWidth, BoardHeight);
        if (WinCondition < 3 || WinCondition > maxWin)
        {
            ErrorMessage = $"Win condition must be between 3 and {maxWin}.";
            return Page();
        }

        config = new GameConfig
        {
            BoardWidth = BoardWidth,
            BoardHeight = BoardHeight,
            WinCondition = WinCondition,
            Name = $"Custom {BoardWidth}x{BoardHeight} Connect {WinCondition}"
        };
    }
    
    switch (Mode)
    {
        case "HvH":
            config.Player1Type = EPlayerType.Human;
            config.Player2Type = EPlayerType.Human;
            break;

        case "HvAI":
            config.Player1Type = EPlayerType.Human;
            config.Player2Type = EPlayerType.Ai;
            Player2Name = "AI";
            break;

        case "AIvAI":
            config.Player1Type = EPlayerType.Ai;
            config.Player2Type = EPlayerType.Ai;
            Player1Name = "AI 1";
            Player2Name = "AI 2";
            break;

        default:
            ErrorMessage = "Invalid game mode.";
            return Page();
    }
    
    var state = new GameState(config, player1Name: Player1Name, player2Name: Player2Name);
    var gameId = await _stateRepo.SaveAsync(state, gameName: null, id: null);
    
    string? join = null;
    if (Mode == "HvH")
    {
        join = await _multiplayerSessionRepoEf.GetOrCreateJoinTokenAsync(Guid.Parse(gameId));
    }

    return RedirectToPage("/Game/GamePlay", new { gameId, join, p = 1 });

}
    
    private static string NewJoinToken() => Guid.NewGuid().ToString("N");

    
    public async Task<IActionResult> OnPostApplyConfig()
    {
        await LoadConfigOptions();

        if (!HasConfigs || string.IsNullOrWhiteSpace(SelectedConfigId))
        {
            ErrorMessage = "Please select a configuration.";
            return Page();
        }

        UsePresetConfig = true;

        var cfg = await _configRepo.LoadAsync(SelectedConfigId);
        BoardWidth = cfg.BoardWidth;
        BoardHeight = cfg.BoardHeight;
        WinCondition = cfg.WinCondition;

        return Page();
    }
    
    private async Task LoadConfigOptions()
    {
        ConfigOptions.Clear();
        var list = await _configRepo.ListAsync(); // returns List<(string id, string description)>

        foreach (var (id, desc) in list)
        {
            ConfigOptions.Add(new SelectListItem(desc, id));
        }
    }
}
