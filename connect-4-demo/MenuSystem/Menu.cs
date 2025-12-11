using System.Linq.Expressions;

namespace MenuSystem;

public class Menu
{
    
    // 3 diff menu items: exit, back1, return
    
    // enum is a fixed collection list of values and the vals are numbers so internally enum is an integer
    // if u don't specify the values in enum then enum starts from 0 and etc
    
    public string Title { get; set; } = default!;
    protected List<MenuItem> _menuItems = new();
    public EMenuLevel Level { get; set; } // we need to know how many items on which level
    // thats why its there ^ 
    
    protected int selectedIndex;
    public Menu(string title, EMenuLevel level)
    {
        Title = title;
        Level = level;

        switch (level) // checking through all levels
        {
            // levels of menu
            case EMenuLevel.First:
                _menuItems.Add(new MenuItem() { Text = "Exit", Type = MenuItemType.Exit });
                break;
            case EMenuLevel.Second:
                _menuItems.Add(new MenuItem() { Text = "Return to Main Menu",  Type = MenuItemType.ReturnToMain });
                _menuItems.Add(new MenuItem() { Text = "Exit", Type = MenuItemType.Exit});
                break;
            case EMenuLevel.Deep:
                _menuItems.Add(new MenuItem() { Text = "Back To Previous Menu", Type =  MenuItemType.Back});
                _menuItems.Add(new MenuItem() { Text = "Return to Main Menu", Type = MenuItemType.ReturnToMain });
                _menuItems.Add(new MenuItem() { Text = "Exit", Type = MenuItemType.Exit  });
                break;
        }

        selectedIndex = 0;
    }
    // maybe I should make the above menu items once and reference them throughout the code?
    
    public void AddMenuItem(string value, Action method)
    {
        foreach (var item in _menuItems)
        {
            if (value == item.Text)
            {
                throw new Exception($"This menu item already exists");
            }
        }
        _menuItems.Insert(0, new MenuItem() { Text = value, MethodToRun = method });

    }

    public MenuItemType Run() // gets an action.... maybe close menu?
    {
        ConsoleKey pressedKey;
        
        while (true)
        {
            Console.Clear();
            DisplayMenu();

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            pressedKey = keyInfo.Key;

            if (pressedKey == ConsoleKey.UpArrow)
            {
                selectedIndex--;
                if (selectedIndex < 0)
                    selectedIndex = _menuItems.Count - 1;
            }
            else if (pressedKey == ConsoleKey.DownArrow)
            {
                selectedIndex++;
                if (selectedIndex >= _menuItems.Count)
                    selectedIndex = 0;
            }
            else if (pressedKey == ConsoleKey.Enter)
            {
                var type = _menuItems[selectedIndex].Type;

                switch (type)
                {
                    case MenuItemType.Exit:
                        return type;
                    case MenuItemType.ReturnToMain:
                        if (Level == EMenuLevel.First)
                        {
                            Console.WriteLine("The main menu is already here.");
                            Console.ReadKey(true);
                            continue;
                        }
                        return type;
                    case MenuItemType.Back:
                        if (Level == EMenuLevel.First)
                        {
                            Console.WriteLine("Cannot go back a level.");
                            Console.ReadKey(true);
                            continue;
                        }
                        return type;

                    default:
                        _menuItems[selectedIndex].MethodToRun?.Invoke();
                        return type;
                }
            }
        }
    }

    
     

    // display menu
        // get user input
        // validate
        // execute choice
        // loop back to top
        //return "FOO";
    // maybe return the function name

    protected void DisplayMenu()
    {
        Console.WriteLine(Title);
        Console.WriteLine("-------------------------");
        for(int i = 0; i < _menuItems.Count; i++)
        {
            string currentOption = _menuItems[i].Text;
            // if its exit, display
            if (i == selectedIndex)
            {
                DrawSelected();
            }
            else
            {
                DrawNotSelected();
            } 
            
            Console.WriteLine($"<< {currentOption} >>");
        } // probably need to add . value
        Console.ResetColor();
        Console.WriteLine("-------------------------");
        
    }

    protected void DrawSelected()
    {
        Console.ForegroundColor = ConsoleColor.Black;
        Console.BackgroundColor = ConsoleColor.White;
    }
    
    protected void DrawNotSelected()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.Black;
    }
    
}