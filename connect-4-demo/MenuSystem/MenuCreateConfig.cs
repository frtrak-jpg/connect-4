using BusinessLogicLayer;

namespace MenuSystem;

public class MenuCreateConfig : Menu
{
    private GameConfig _newConfig;
    private int _width;
    private int _height;
    private int _winCondition;
    public MenuCreateConfig(string title, EMenuLevel level) : base(title, level)
    {
        Title = title;
        Level = level;
        // MenuItems.Add(new MenuItem(){Text = "Save"});
        // MenuItems.Add(new MenuItem(){Text = "Width"});
        // MenuItems.Add(new MenuItem(){Text = "Height"});
        // MenuItems.Add(new MenuItem(){Text = "WinCon"});
        _newConfig = new GameConfig();
    }
    
    public new GameConfig? Run()
    {
        var loop = true;

        while (loop)
        {
            Console.Clear();
            Console.WriteLine("Assemble your new configuration.");
            Console.WriteLine("Arrow keys = navigate, Enter = edit, S = save, Esc = cancel");
            DisplayMenu();

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            ConsoleKey pressedKey = keyInfo.Key;

            switch (pressedKey)
            {
                case ConsoleKey.UpArrow:
                    SelectedIndex--;
                    if (SelectedIndex < 0)
                        SelectedIndex = MenuItems.Count - 1;
                    break;

                case ConsoleKey.DownArrow:
                    SelectedIndex++;
                    if (SelectedIndex >= MenuItems.Count)
                        SelectedIndex = 0;
                    break;

                case ConsoleKey.Enter:
                    var option = MenuItems[SelectedIndex];
                    var name = option.Text;

                    if (name == "Width" || name == "Height" || name == "WinCon")
                    {
                        Console.Clear();
                        Console.WriteLine($"Input a value for \"{option.Text.ToLower()}\":");
                        var value = PickParameter();
                        option.Value = value;
                        ConfigCreation(option);
                    }
                    else if (name == "Save")
                    {
                        if (CanSave())
                        {
                            SaveConfig();
                            loop = false;
                        }
                        else
                        {
                            Console.WriteLine("Please fill all parameters before saving.");
                            Console.ReadKey(true);
                        }
                    }
                    
                    break;
            }
        }

        return _newConfig;
    }
    
    private bool CanSave()
    {
        return _newConfig.BoardWidth > 0 &&
               _newConfig.BoardHeight > 0 &&
               _newConfig.WinCondition > 0;
    }
    
    private int? PickParameter()
    {
        while (true)
        {
            
            var userInput = Console.ReadLine();
            
            if (userInput == null)
            {
                continue;
            }
            

            if (int.TryParse(userInput, out int value))
            {
                return value;
            }
        }
    }
    
    private void ConfigCreation(MenuItem option)
    {
        var value = option.Value ?? 0;

        switch (option.Text)
        {
            case "Width":
                _width = value;
                _newConfig.BoardWidth = value;
                break;

            case "Height":
                _height = value;
                _newConfig.BoardHeight = value;
                break;

            case "WinCon":
                _winCondition = value;
                _newConfig.WinCondition = value;
                break;

            case "Save":
                SaveConfig();
                break;
        }
    }
    
    private void SaveConfig()
    {
        if (_width == 0 || _height == 0 || _winCondition == 0)
        {
            Console.WriteLine("All parameters must be set before saving.");
            Console.ReadKey();
            return;
        }

        // сохраним через репозиторий
        Console.WriteLine("Configuration saved!");
        Console.ReadKey();
    }
    
    private void DisplayListOfConfigs()
    {
        Console.WriteLine("-------------------------");
        Console.WriteLine("List of Configurations:");
        // fetch from the database, display
        Console.WriteLine("--------------------------");
        Console.WriteLine("-------------------------");
        
    }

    protected override void DisplayMenu()
    {
        Console.WriteLine(Title);
        DisplayListOfConfigs();
        Console.WriteLine("-------------------------");
        for (int i = 0; i < MenuItems.Count; i++)
        {
            var item = MenuItems[i];
            string currentOption = item.Text;
            string valueText = item.Value?.ToString() ?? "??";
            
            if (i == SelectedIndex)
            {
                DrawSelected();
            }
            else
            {

                DrawNotSelected();

            }

            Console.Write($"{currentOption}: << {valueText} >>");
            Console.WriteLine();
        }
        Console.ResetColor();
        Console.WriteLine("-------------------------");
    }
}