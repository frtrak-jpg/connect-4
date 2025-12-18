using MenuSystem;

namespace ConsoleApp;

public class SaveGameController
{
    public SaveGameController()
    {
        
    }

    public void Run()
    {
        
    }

    public void SaveGameMenu()
    {
        Console.Clear();
        Console.WriteLine("Do you want to save the Game?");
        Console.WriteLine("Yes");
        Console.WriteLine("No");
        Console.WriteLine("Cancel");
        SaveFlow();
        
    }

    public void EscGame()
    {
        Console.Clear();
        Console.WriteLine("Choose");
        Console.WriteLine("Leave and Save the Game");
        Console.WriteLine("Just leave");
        Console.WriteLine("Cancel");
    }
    
    private string SaveFlow()
    {
        
        Console.Clear();
        Console.WriteLine("Name your game (leave empty for default):");
        var gameName = Console.ReadLine();

        // AddBoardSnapshot();
        //
        // var saveId = _repoGameStateRepo.SaveAsync(GameState, gameName, null).Result;

        Console.WriteLine();
        Console.WriteLine("Saved! Press any key to continue...");
        Console.ReadKey(true);
        return "";
    }
}