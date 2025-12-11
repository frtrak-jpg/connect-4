namespace MenuSystem;

public class MenuConfig : Menu
{
    
    public MenuConfig(string title, EMenuLevel level) : base(title, level)
    {
        Title = title;
        Level = level;
        _menuItems.Add(new MenuItem(){Text = "Create a New Configuration"});
        _menuItems.Add(new MenuItem(){Text = "Edit a configuration"}); // press Esc to go back
    }

    private void DisplayListOfConfigs()
    {
        Console.WriteLine("-------------------------");
        Console.WriteLine("List of Configurations:");
        // fetch from the database, display
        Console.WriteLine("---------------------------");
        Console.WriteLine("-------------------------");
        
    }

    protected new void DisplayMenu()
    {
        Console.WriteLine(Title);
        DisplayListOfConfigs();
        Console.WriteLine("-------------------------");
        for (int i = 0; i < _menuItems.Count; i++)
        {
            string currentOption = _menuItems[i].Text;
            if (i == selectedIndex)
            {
                DrawSelected();
            }
            else
            {

                DrawNotSelected();

            }

            Console.Write($"<< {currentOption} >>");
        }

        Console.ResetColor();
        Console.WriteLine("-------------------------");
    }
}