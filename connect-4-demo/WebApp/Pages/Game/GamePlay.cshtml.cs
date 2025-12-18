using BusinessLogicLayer;
using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace WebApp.Pages.Game;

public class GamePlayModel : PageModel
{
    private readonly IRepoGameState<GameState> _stateRepo;
    private readonly AppDbContext _db;
    private readonly ILogger<GamePlayModel> _logger;

    public GamePlayModel(IRepoGameState<GameState> stateRepo, 
        AppDbContext db, ILogger<GamePlayModel> logger)
    {
        _stateRepo = stateRepo;
        _db = db;
        _logger = logger;
    }
    
    [BindProperty(SupportsGet = true)]
    public int? MoveCount { get; set; }

    // -------- URL params --------
    [BindProperty(SupportsGet = true)]
    public string? GameId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Join { get; set; }   // multiplayer token

    [BindProperty(SupportsGet = true)]
    public int P { get; set; } = 1;     // seat (1 or 2)
    
    [BindProperty(SupportsGet = true)]
    public int AiTick { get; set; } = 0; // защита от бесконечных авто-обновлений

    // -------- UI inputs --------
    [BindProperty]
    public string SaveName { get; set; } = "";

    // -------- Page state --------
    public string? ErrorMessage { get; set; }
    public string? MoveMessage { get; set; }
    public string? SaveMessage { get; set; }
    public ECellState[,] Board { get; set; } = default!;


    public GameState? State { get; set; }
    public GameBrain? GameBrain { get; set; }

    public bool IsMyTurn { get; set; }
    public int CurrentTurn { get; set; }

    // For multiplayer UI (share link)
    public string? ShareUrl { get; set; }

    public async Task OnGet()
    {
        await ResolveGameIdFromJoinTokenIfNeeded();
        await LoadGame();

        if (State == null || GameBrain == null) return;

        BuildShareUrl();

        CurrentTurn = State.BoardSnapshots.Count; // или твой move count, если есть отдельно
        ComputeIsMyTurn();
        if (!GameBrain.IsCurrentPlayerAi()) AiTick = 0;

        // Если сейчас AI должен ходить — делаем один AI ход прямо на GET (как у тебя в примере)
        // Это удобно и для AIvAI и для HvAI после reload.
        if (!State.IsFinished && GameBrain.IsCurrentPlayerAi())
        {
            await DoAiStepAndPersist();
            await LoadGame(); // reload after AI move
            ComputeIsMyTurn();
        }
    }

    public async Task<IActionResult> OnPostMove(int column) // column 1-based from UI
    {
        await ResolveGameIdFromJoinTokenIfNeeded();
        await LoadGame();

        if (State == null || GameBrain == null) return Page();

        if (State.IsFinished)
        {
            MoveMessage = "Game is already finished!";
            return Page();
        }

        ComputeIsMyTurn();
        if (!IsMyTurn)
        {
            MoveMessage = "It's not your turn!";
            return Page();
        }
        _logger.LogInformation(
            "POST Move: received column={Column}, P={Player}, width={Width}",
            column, P, State!.GameConfig.BoardWidth);

        var x = column - 1;
       
        if (x < 0 || x >= State.GameConfig.BoardWidth)
        {
            MoveMessage = "Invalid column!";
            return Page();
        }
        
        var y = GameBrain.ProcessMove(x);
        if (y == -1)
        {
            MoveMessage = "Column is full!";
            return Page();
        }
        
        _logger.LogInformation(
            "Computed move: x={X}, y={Y}, nextPlayerRed={IsRed}",
            x, y, GameBrain!.IsNextPlayerRed());


        // победа/ничья
        var win = GameBrain.GetWinner(x, y);
        ApplyWinner(win);

        await _stateRepo.SaveAsync(State, State.GameName, GameId);
        _logger.LogInformation(
            "Board snapshot count={Count}",
            State.BoardSnapshots.Count);


        // AI ответ (для HvAI)
        if (!State.IsFinished && GameBrain.IsCurrentPlayerAi())
        {
            await DoAiStepAndPersist();
        }

        await LoadGame();
        ComputeIsMyTurn();
        return Page();
    }

    public async Task<IActionResult> OnPostSave()
    {
        await ResolveGameIdFromJoinTokenIfNeeded();
        await LoadGame();

        if (State == null) return Page();

        SaveMessage = "Saving...";
        await _stateRepo.SaveAsync(State, string.IsNullOrWhiteSpace(SaveName) ? State.GameName : SaveName, GameId);
        SaveMessage = "Saved!";
        return Page();
    }

    // ---------- helpers ----------

    private async Task ResolveGameIdFromJoinTokenIfNeeded()
    {
        if (!string.IsNullOrWhiteSpace(GameId)) return;
        if (string.IsNullOrWhiteSpace(Join)) return;

        var session = await _db.MultiplayerSessions.FirstOrDefaultAsync(s => s.JoinToken == Join);
        if (session == null)
        {
            ErrorMessage = "Invalid join link.";
            return;
        }

        GameId = session.GameStateId.ToString();
    }

    private async Task LoadGame()
    {
        if (string.IsNullOrWhiteSpace(GameId))
        {
            ErrorMessage = "No game id provided.";
            return;
        }

        var loaded = await _stateRepo.LoadAsync(GameId, MoveCount);
        if (loaded == null)
        {
            ErrorMessage = "Game not found.";
            return;
        }

        State = loaded;

        Board = State.GetLastBoard();

        // IMPORTANT: создаём GameBrain поверх загруженного GameState
        GameBrain = new GameBrain(State.GameConfig, State.Player1Name, State.Player2Name, State);

        // базовая валидация
        if (State.GameConfig.WinCondition > Math.Min(State.GameConfig.BoardWidth, State.GameConfig.BoardHeight))
        {
            ErrorMessage = "Invalid configuration: WinCondition is larger than board size.";
        }
    }

    private void ComputeIsMyTurn()
    {
        if (State == null || GameBrain == null)
        {
            IsMyTurn = false;
            return;
        }

        if (State.IsFinished)
        {
            IsMyTurn = false;
            return;
        }

        var currentSeat = GameBrain.IsNextPlayerRed() ? 1 : 2;

        // В multiplayer: оба Human, но “мой ход” только если мой seat совпал
        // В HvAI: если текущий seat — AI, то IsMyTurn=false
        var isAiTurn = GameBrain.IsCurrentPlayerAi();
        IsMyTurn = (P == currentSeat) && !isAiTurn;
    }

    private async Task DoAiStepAndPersist()
    {
        if (State == null || GameBrain == null) return;
        if (State.IsFinished) return;
        if (!GameBrain.IsCurrentPlayerAi()) return;

        // Твой GameBrain.ProcessAiMove() возвращает y (как у тебя в консоли).
        var y = GameBrain.ProcessAiMove();

        // Чтобы проверить победу, нужен x. Самый надёжный вариант — найти разницу в snapshots:
        var (x, yy) = FindLastMove(State);
        var win = (x >= 0 && yy >= 0) ? GameBrain.GetWinner(x, yy) : ECellState.Empty;

        ApplyWinner(win);

        await _stateRepo.SaveAsync(State, State.GameName, GameId);
    }

    private void ApplyWinner(ECellState winCell)
    {
        if (State == null || GameBrain == null) return;
        
        if (winCell == ECellState.RWIN)
        {
            State.IsFinished = true;
            State.Winner = State.Player1Name;
            MoveMessage = $"{State.Player1Name} wins!";
        }
        else if (winCell == ECellState.YWIN)
        {
            State.IsFinished = true;
            State.Winner = State.Player2Name;
            MoveMessage = $"{State.Player2Name} wins!";
        }
    }

    private void BuildShareUrl()
    {
        if (string.IsNullOrWhiteSpace(GameId)) return;

        var request = HttpContext.Request;
        var otherP = P == 1 ? 2 : 1;

        // Вариант 1: share по gameId (проще)
        ShareUrl = $"{request.Scheme}://{request.Host}/Game/GamePlay?gameId={GameId}&p={otherP}";

        // Вариант 2: если у тебя join token — можно отдавать его вместо gameId
        // ShareUrl = $"{request.Scheme}://{request.Host}/Game/GamePlay?join={Join}&p={otherP}";
    }

    private static (int x, int y) FindLastMove(GameState state)
    {
        if (state.BoardSnapshots.Count < 2) return (-1, -1);

        var prev = state.BoardSnapshots[^2];
        var curr = state.BoardSnapshots[^1];

        for (int x = 0; x < curr.Length; x++)
        {
            for (int y = 0; y < curr[x].Length; y++)
            {
                if (prev[x][y] != curr[x][y] && curr[x][y] != ECellState.Empty)
                    return (x, y);
            }
        }
        return (-1, -1);
    }
}
