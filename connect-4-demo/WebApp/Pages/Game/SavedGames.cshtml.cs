using BusinessLogicLayer;
using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Pages.Game;

public class SavedGamesModel : PageModel
{
    private readonly IRepoGameState<GameState> _stateRepo;
    private readonly AppDbContext _db;

    public SavedGamesModel(IRepoGameState<GameState> stateRepo, AppDbContext db)
    {
        _stateRepo = stateRepo;
        _db = db;
    }

    // --- GET params ---
    [BindProperty(SupportsGet = true)]
    public string? SelectedId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int MoveIndex { get; set; } = -1; // -1 = latest

    // --- POST inputs ---
    [BindProperty]
    public string RenameTo { get; set; } = "";

    // --- UI data ---
    public List<GameListItem> Games { get; set; } = new();
    public GameState? Selected { get; set; }
    public ECellState[,]? PreviewBoard { get; set; }

    public string? Message { get; set; }

    public record GameListItem(string Id, string Title);

    public async Task OnGet()
    {
        await LoadList();

        if (string.IsNullOrWhiteSpace(SelectedId) && Games.Count > 0)
            SelectedId = Games[0].Id;

        await LoadSelected();
    }

    public async Task<IActionResult> OnPostSelect()
    {
        // dropdown submit
        return RedirectToPage(new { SelectedId, MoveIndex });
    }

    public async Task<IActionResult> OnPostContinue(int p = 1)
    {
        if (string.IsNullOrWhiteSpace(SelectedId))
            return RedirectToPage();

        // Continue from chosen move:
        // We'll send moveCount = MoveIndex + 1 (snapshots count to keep).
        // If MoveIndex == -1 => omit moveCount (continue from latest).
        if (MoveIndex >= 0)
        {
            return RedirectToPage("/Game/GamePlay", new { gameId = SelectedId, p, moveCount = MoveIndex + 1 });
        }

        return RedirectToPage("/Game/GamePlay", new { gameId = SelectedId, p });
    }

    public async Task<IActionResult> OnPostDelete()
    {
        if (string.IsNullOrWhiteSpace(SelectedId))
            return RedirectToPage();

        await _stateRepo.DeleteAsync(SelectedId);

        // after delete, go back to list (newest will become first)
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRename()
    {
        if (string.IsNullOrWhiteSpace(SelectedId))
            return RedirectToPage();

        if (string.IsNullOrWhiteSpace(RenameTo) || RenameTo.Length > 50)
        {
            Message = "Invalid name.";
            await LoadList();
            await LoadSelected();
            return Page();
        }

        var state = await _stateRepo.LoadAsync(SelectedId, null);

        // rename save: SaveAsync(domain, gameName, id)
        // id MUST be the same so we update existing record
        await _stateRepo.SaveAsync(state, RenameTo, SelectedId);

        return RedirectToPage(new { SelectedId, MoveIndex });
    }

    // ---------------- helpers ----------------

    private async Task LoadList()
    {
        // We want CreatedAt newest->oldest for dropdown display.
        var items = await _db.GameStates
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new
            {
                Id = x.Id.ToString(),
                Name = x.GameName,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        Games = items
            .Select(x =>
            {
                var name = string.IsNullOrWhiteSpace(x.Name) ? x.Id : x.Name;
                var title = $"{name} — {x.CreatedAt:yyyy-MM-dd HH:mm}";
                return new GameListItem(x.Id, title);
            })
            .ToList();
    }

    private async Task LoadSelected()
    {
        if (string.IsNullOrWhiteSpace(SelectedId))
        {
            Selected = null;
            PreviewBoard = null;
            return;
        }

        Selected = await _stateRepo.LoadAsync(SelectedId, null);

        if (Selected.BoardSnapshots.Count == 0)
        {
            PreviewBoard = JsonArrayHelper.GetEmptyBoard(Selected.GameConfig);
            MoveIndex = -1;
            return;
        }

        var lastIndex = Selected.BoardSnapshots.Count - 1;

        // normalize MoveIndex
        if (MoveIndex < 0) MoveIndex = lastIndex;
        if (MoveIndex > lastIndex) MoveIndex = lastIndex;

        var jagged = Selected.BoardSnapshots[MoveIndex];
        PreviewBoard = JsonArrayHelper.ToGameboard(jagged);
    }
}
