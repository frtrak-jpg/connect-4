using System.Text.RegularExpressions;
using BusinessLogicLayer;
using DAL;

namespace ConsoleApp;

public class GameConfigController
{
    private GameConfig newConfig;
    private List<ConfigMenuItem> _menuItems = new()
    {
        new ConfigMenuItem(){Name = "Width"},
        new ConfigMenuItem(){Name = "Height"},
        new ConfigMenuItem(){Name = "Win Condition"},
        new ConfigMenuItem(){Name = "Create Configuration"}
    };

    private Dictionary<string, int> dict = new()
    {
        {"Width",0},
        {"Height",0},
        {"Win Condition",0}
    };

    private bool _pressedEnter;

    private int selectedIndex;
    private readonly IRepo<GameConfig> _gameConfRepo;
    public GameConfigController(IRepo<GameConfig> gameConfigRepository)
    {
        _gameConfRepo = gameConfigRepository;
        selectedIndex = 0;
        newConfig = new();

    }
    
    // call the menu system item, send to the controller
    // display the current configurations
    // pick one, display it, and let the user change the settings
    // then display a save button, delete button
    // Do you want to save? 
    // yes
    // no

    public List<(string id, string description)> GetAllConfigs()
        => _gameConfRepo.List();

    public GameConfig GetConfig(string id)
        => _gameConfRepo.Load(id);
    
    public string SaveConfig(GameConfig config)
        => _gameConfRepo.Save(config);
    
    public void DeleteConfig(string id)
        => _gameConfRepo.Delete(id);

    public void ConfigLoop()
    {
        Console.WriteLine("");
        _pressedEnter = false;

        var loop = true;
        do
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
                    selectedIndex--;
                    if (selectedIndex < 0)
                        selectedIndex = _menuItems.Count - 1;
                    break;
                case ConsoleKey.DownArrow:
                    selectedIndex++;
                    if (selectedIndex >= _menuItems.Count)
                        selectedIndex = 0;
                    break;

                case ConsoleKey.Enter:
                    var option = _menuItems[selectedIndex];

                    Console.Clear();
                    Console.WriteLine($"Input a value for \"{option.Name.ToLower()}\":");
                    var value = PickParameter();
                    option.Value = value;
                    ConfigCreation(option);

                    break;
                    // and then draw it different.....
                    // draw it white, the bg with the number black maybe
                    // need to find out which parameter is at work. height, etc
                case ConsoleKey.Escape:
                    // if previous key was enter, unselect the selected
                    // if it wasnt, then go back? or just click exit like a normal person
                    loop = false;
                    break;
                
            }
        } while (loop);

    }

    private bool CheckUserValue(int userValue, ConfigMenuItem item)
    {
        if (item.Name == "Win Condition")
        {
            
        }
        return true;
    }

    private void ConfigCreation(ConfigMenuItem configItem)
    {

        if (configItem.Value == null)
        {
            return;
        }
        switch (configItem.Name)
        {
            case "Width":
                newConfig.BoardWidth = configItem.Value ?? 0;
                break;
            case "Height":
                newConfig.BoardHeight = configItem.Value ?? 0;
                break;
            case "WinCon":
                newConfig.WinCondition = configItem.Value ?? 0;
                break;
        }
        
    }

    private int? PickParameter()
    {
        // makes a loop where the person has to pick a parameter
        // string pattern = @"(?<=<<\s*)\d+";
        // Regex re = new Regex(pattern);
        while (true)
        {
            
            var userInput = Console.ReadLine();
            
            if (userInput == null)
            {
                Console.WriteLine(0);
                continue;
            }
            
            //var match  = re.Match(userInput);

            if (int.TryParse(userInput, out int value))
            {
                return value;
            }
        }
    }
    
    
    private void DisplayMenu(int? userAnswer = null)
    {
        Console.WriteLine("-------------------------");
        for(int i = 0; i < _menuItems.Count; i++)
        {
            var item  = _menuItems[i];
            string currentOption = item.Name;
            string valueText = item.Value?.ToString() ?? "??";
            // if its exit, display
            if (i == selectedIndex)
            {
                if (_pressedEnter)
                {
                    DrawSelected();
                    Console.Write($"{currentOption} << ");
                    DrawNotSelected();
                    Console.Write($"{valueText} ");
                    DrawSelected();
                    Console.Write(">>");
                }
                else
                {
                    DrawSelected();
                }
            }
            else
            {
                DrawNotSelected();
                
            }
            Console.WriteLine($"{currentOption}: << {valueText} >>");
        }
        Console.ResetColor();
        Console.WriteLine("-------------------------");
        
    }

    private void DrawSelected()
    {
        Console.ForegroundColor = ConsoleColor.Black;
        Console.BackgroundColor = ConsoleColor.White;
    }
    
    private void DrawNotSelected()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.Black;
    }
    
}