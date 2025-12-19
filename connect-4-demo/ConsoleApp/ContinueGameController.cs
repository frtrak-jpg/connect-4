using BusinessLogicLayer;
using DAL;
using MenuSystem;

namespace ConsoleApp;

public class ContinueGameController
{
    private readonly IRepoGameState<GameState> _repo;

    public ContinueGameController(IRepoGameState<GameState> repo)
    {
        _repo = repo;
    }
    
    public GameState? Run()
    {
        var result = BuildContinueMenu().Run();
        
        if  (result == null) return null;
        
        if (result.Action == EMenuAction.Delete && result.Value != null)
        {
            _repo.DeleteAsync(result.Value).Wait();
            Console.Clear();
            Console.WriteLine("Game Deleted Successfully");
            Thread.Sleep(3000);
            return null;
        }

        if (result.Action != EMenuAction.Select || string.IsNullOrWhiteSpace(result.Value))
        {
            return null;
        }
        
        return ShowGameDetailsAndPickMove(result.Value);
    }
    
    private GameState? ShowGameDetailsAndPickMove(string gameId)
    {
        var fullState = _repo.LoadAsync(gameId, null).Result;
        int maxMove = Math.Max(0, fullState.BoardSnapshots.Count - 1);
        var detailsMenu = BuildGameDetailsMenu(fullState, maxMove);
        
        var result = detailsMenu.Run();

        if (result == null) return null;

        if (result.Action is EMenuAction.Back or EMenuAction.MainMenu or EMenuAction.Exit)
        {
            return null;
        }

        if (result.Action == EMenuAction.Delete)
        {
            _repo.DeleteAsync(gameId).Wait();
            Console.Clear();
            Console.WriteLine($"Successfully deleted the game");
            Console.WriteLine("Loading....");
            Thread.Sleep(2000);
            return null;
        }

        if (result.Action != EMenuAction.Select ||
            string.IsNullOrWhiteSpace(result.Value))
        {
            return null;
        }

        if (!int.TryParse(result.Value, out var startMove))
        {
            startMove = 0;
        }

        startMove = Math.Clamp(startMove, 0, maxMove);
        return _repo.LoadAsync(gameId, startMove).Result;
    }

    private Menu BuildContinueMenu()
    {
        var items = _repo.ListAsync().Result;
        var menu = new Menu("Continue Game", EMenuLevel.Second);
        Menu continueMenu = MenuBuilder.BuildListMenuStatic(items, menu, "No saved games found");
        return continueMenu;
    }

    private Menu BuildGameDetailsMenu(GameState state, int maxMove)
    {
        var gameDetailsMenu = new Menu("Game Details", EMenuLevel.Deep);
        
        gameDetailsMenu.AddMenuItem("Delete this Game", () => new MenuResult(EMenuAction.Delete));
        gameDetailsMenu.AddMenuItem("Continue from...", () =>
        {
            return BuildContinueFromMoveMenu(maxMove).Run();
        });
        
        var createdAt = state.CreatedAt.ToString("yyyy-dd-MM HH:mm:ss");
        
        gameDetailsMenu.AddMenuItem($"Created At: {createdAt}", () 
            => new MenuResult(EMenuAction.None));
        gameDetailsMenu.AddMenuItem($"{state.GameType}", () 
            => new MenuResult(EMenuAction.None));
        gameDetailsMenu.AddMenuItem($"{(state.IsFinished ? "Finished" : "Not Finished")}", () => 
            new MenuResult(EMenuAction.None));
        gameDetailsMenu.AddMenuItem($"Moves: {maxMove}", () => new MenuResult(EMenuAction.None));
        gameDetailsMenu.AddMenuItem($"Winner: {(state.Winner ?? "None")}", () => new MenuResult(EMenuAction.None));
        gameDetailsMenu.AddMenuItem($"Name: {(state.GameName) ?? createdAt}", () => new MenuResult(EMenuAction.None));
        return gameDetailsMenu;
    }

    private Menu BuildContinueFromMoveMenu(int maxMove)
    {
        var menu = new Menu("Pick which move to continue from", EMenuLevel.Deep);

        menu.AddMenuItem("Custom...", () =>
        {
            var move = AskMoveIndex(maxMove);
            if (move == null)
            {
                return new MenuResult(EMenuAction.Back);
            }
            return new MenuResult(EMenuAction.Select, move.Value.ToString());
        });

        menu.AddMenuItem("Start from Beginning", () => 
            new MenuResult(EMenuAction.Select, "1"));
        menu.AddMenuItem("Continue from Last Move", () => 
            new MenuResult(EMenuAction.Select, maxMove.ToString()));
        return menu;
    }
    
    private int? AskMoveIndex(int maxMove)
    {
        
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Enter which move to start from (0..{maxMove})");
            Console.WriteLine("Press ENTER without input to go back");
            Console.Write("> ");

            var input = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(input))
                return null;
            
            if (int.TryParse(input, out var move) &&
                move >= 0 &&
                move <= maxMove)
            {
                return move;
            }

            Console.WriteLine("Invalid move. Press any key...");
            Console.ReadKey(true);
            Thread.Sleep(2000);
        }
    }
}
