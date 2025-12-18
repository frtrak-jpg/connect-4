using BusinessLogicLayer;

namespace MenuSystem;

public class MenuConfig : Menu
{
    private GameConfig Config;
    
    public MenuConfig(string title, EMenuLevel level, GameConfig? config) : base(title, level)
    {
        if (config != null)
        {
            Config = config;
        }
        else
        {
            Config = new GameConfig();
        }
        
    }
    
    protected override string GetMenuItemString(MenuItem item)
    {
        string currentOption = item.Text;
        string valueText = item.Value?.ToString() ?? "??";
        return $"{currentOption}: << {valueText} >>";
    }

    private string? DisplayForNewValue(MenuItem item)
    {
        Console.Clear();
        Console.WriteLine($"Type in a new value for {item.Text.ToLower()}.");
        var input =  Console.ReadLine();
        return input;
    }

    private string ValidateValue(string? userInput)
    {
        switch (userInput)
        {
            case null:
                return "";
            case "Width":
                break;
        }

        return "";
    }
    
    

    protected override void DisplayMenu()
    {
        Console.WriteLine(Title);
        Console.WriteLine("-------------------------");
        for (int i = 0; i < MenuItems.Count; i++)
        {
            var item = MenuItems[i];
            
            if (i == SelectedIndex) {DrawSelected();}
            else {DrawNotSelected();}

            Console.Write($"{GetMenuItemString(item)}");
            Console.WriteLine();
        }
        Console.ResetColor();
        Console.WriteLine("-------------------------");
    }
}