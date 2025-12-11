namespace MenuSystem;

public class MenuContinueGame : Menu
{
    public MenuContinueGame(string title, EMenuLevel level, string listTitle) : base(title, level)
    {
        Title = title;
        Level = level;
        _menuItems.Add(new MenuItem(){Text = "Pick a Game to Continue", Type = MenuItemType.Other}); // press Esc to go back
    }
    
    private void DisplayListOfSavedGames()
    {
        Console.WriteLine("-------------------------");
        Console.WriteLine("List of Saved Games:");
        // fetch from the database, display
        Console.WriteLine("---------------------------");
        Console.WriteLine("-------------------------");
    }
}