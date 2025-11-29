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
                _menuItems.Add(new MenuItem() { Value = "Exit" });
                break;
            case EMenuLevel.Second:
                _menuItems.Add(new MenuItem() { Value = "Return to Main Menu" });
                _menuItems.Add(new MenuItem() { Value = "Exit" });
                break;
            case EMenuLevel.Deep:
                _menuItems.Add(new MenuItem() { Value = "Back To Previous Menu" });
                _menuItems.Add(new MenuItem() { Value = "Return to Main Menu" });
                _menuItems.Add(new MenuItem() { Value = "Exit" });
                break;
        }

        selectedIndex = 0;
    }
    // maybe I should make the above menu items once and reference them throughout the code?
    
    public void AddMenuItem(string value, Action method)
    {
        foreach (var item in _menuItems)
        {
            if (value == item.Value)
            {
                throw new Exception($"This menu item already exists");
            }
        }
        _menuItems.Insert(0, new MenuItem() { Value = value, MethodToRun = method });

    }

    public int Run() // this will start my menu up and run it
    {

        ConsoleKey pressedKey;

        do
        {
            Console.Clear();
            DisplayMenu();
            
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            pressedKey = keyInfo.Key;

            if (pressedKey == ConsoleKey.UpArrow)
            {
                selectedIndex--;
                if (selectedIndex < 0)
                {
                    selectedIndex = _menuItems.Count - 1;
                }
            }
            else if (pressedKey == ConsoleKey.DownArrow)
            {
                selectedIndex++;
                if (selectedIndex >= _menuItems.Count)
                {
                    selectedIndex = 0;
                }
            }
            
        } while (pressedKey != ConsoleKey.Enter);
        
        switch (_menuItems[selectedIndex].Value)
        {
            case "Exit":
                selectedIndex = _menuItems.Count - 1;
                break;
            case "Return to Main Menu":
                if (Level == EMenuLevel.First){Console.WriteLine("The main menu is already here.");}
                else {selectedIndex = _menuItems.Count - 2;}
                break;
            case "Back To Previous Menu":
                if (Level == EMenuLevel.First) {Console.WriteLine("Cannot go back a level.");}
                else
                { 
                    selectedIndex = _menuItems.Count - 3;
                }
                break;
            default:
                _menuItems[selectedIndex].MethodToRun.Invoke();
                break;
        }
        return selectedIndex;
    }
    
     

    // display menu
        // get user input
        // validate
        // execute choice
        // loop back to top
        //return "FOO";
    // maybe return the function name

    private void DisplayMenu()
    {
        Console.WriteLine(Title);
        Console.WriteLine("-------------------------");
        for(int i = 0; i < _menuItems.Count; i++)
        {
            string currentOption = _menuItems[i].Value;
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