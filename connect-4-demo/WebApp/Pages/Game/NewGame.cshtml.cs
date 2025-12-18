using BusinessLogicLayer;
using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Pages.Game;

public class NewGameModel : PageModel
{
    private readonly IRepoGameConfig<GameConfig> _configRepo;
    private readonly IRepoGameState<GameState> _stateRepo;

    public NewGameModel(IRepoGameConfig<GameConfig> configRepo, IRepoGameState<GameState> stateRepo)
    {
        _configRepo = configRepo;
        _stateRepo = stateRepo;
    }

    // Dropdown data
    public List<SelectListItem> ConfigOptions { get; set; } = new();
    [BindProperty] public bool UsePresetConfig { get; set; } = true;

    [BindProperty] public int BoardWidth { get; set; } = 7;
    [BindProperty] public int BoardHeight { get; set; } = 6;
    [BindProperty] public int WinCondition { get; set; } = 4;
    
// Для UI: есть ли вообще конфиги
    public bool HasConfigs => ConfigOptions.Count > 0;

    // Form fields
    [BindProperty] public string? SelectedConfigId { get; set; }

    // Values: "HvH", "HvAI", "AIvAI"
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
            UsePresetConfig = false; // если конфигов нет — сразу ручной режим
        }

        
        // default select first config
        if (string.IsNullOrWhiteSpace(SelectedConfigId) && ConfigOptions.Count > 0)
        {
            SelectedConfigId = ConfigOptions[0].Value;
        }
    }

    public async Task<IActionResult> OnPost()
    {
        await LoadConfigOptions();
        // Если включили preset — подтягиваем значения из выбранной конфигурации,
        // чтобы UI сразу показал актуальные (и держал их disabled).
        if (UsePresetConfig)
        {
            if (!HasConfigs)
            {
                UsePresetConfig = false; // нет конфигов — принудительно manual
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
            // Manual: можно слегка "поджать" WinCondition под размер доски,
            // чтобы не зависнуть в невалидном состоянии при переключении.
            var maxWin = Math.Min(BoardWidth, BoardHeight);
            if (WinCondition > maxWin) WinCondition = maxWin;
            if (WinCondition < 3) WinCondition = 3;
        }

        return Page();
    }
    

    public async Task<IActionResult> OnPostStart() {
    await LoadConfigOptions();

    // sanitize names
    Player1Name = (Player1Name ?? "").Trim();
    Player2Name = (Player2Name ?? "").Trim();

    if (Player1Name.Length == 0) Player1Name = "Player 1";
    if (Player2Name.Length == 0) Player2Name = "Player 2";

    // HvH: names cannot be the same
    if (Mode == "HvH" && string.Equals(Player1Name, Player2Name, StringComparison.OrdinalIgnoreCase))
    {
        ErrorMessage = "Player names cannot be the same.";
        return Page();
    }

    // -------- choose config source: preset or manual --------
    GameConfig config;

    if (UsePresetConfig)
    {
        // preset selected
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

        // (optional) keep manual fields in sync in UI
        BoardWidth = config.BoardWidth;
        BoardHeight = config.BoardHeight;
        WinCondition = config.WinCondition;
    }
    else
    {
        // manual picked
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

    // -------- apply mode -> player types --------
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

    // create + save
    var state = new GameState(config, player1Name: Player1Name, player2Name: Player2Name);
    var gameId = await _stateRepo.SaveAsync(state, gameName: null, id: null);

    return RedirectToPage("/Game/GamePlay", new { gameId, p = 1 });
}

    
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
