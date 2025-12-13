using System.Linq.Expressions;

namespace MenuSystem;

public class Menu
{
    
    // 3 diff menu items: exit, back1, return
    
    // enum is a fixed collection list of values and the vals are numbers so internally enum is an integer
    // if u don't specify the values in enum then enum starts from 0 and etc
    
    public string Title { get; set; } = default!;
    protected List<MenuItem> MenuItems = new();
    public EMenuLevel Level { get; set; } // we need to know how many items on which level
    // thats why its there ^ 
    
    protected int SelectedIndex;
    public Menu(string title, EMenuLevel level)
    {
        Title = title;
        Level = level;

        switch (level) // checking through all levels
        {
            case EMenuLevel.First:
                MenuItems.Add(new MenuItem() { Text = "Exit"});
                break;
            case EMenuLevel.Second:
                MenuItems.Add(new MenuItem() { Text = "Return to Main Menu"});
                MenuItems.Add(new MenuItem() { Text = "Exit"});
                break;
            case EMenuLevel.Deep:
                MenuItems.Add(new MenuItem() { Text = "Back to Previous Menu"});
                MenuItems.Add(new MenuItem() { Text = "Return to Main Menu"});
                MenuItems.Add(new MenuItem() { Text = "Exit"});
                break;
        }

        SelectedIndex = 0;
    }
    // maybe I should make the above menu items once and reference them throughout the code?
    
    public void AddMenuItem(string value, Func<string>? method)
    {
        foreach (var item in MenuItems)
        {
            if (value == item.Text)
            {
                throw new Exception($"This menu item already exists");
            }
        }
        MenuItems.Insert(0, new MenuItem() { Text = value, MethodToRun = method });

    }

    public string Run()
    {
        
        ConsoleKey pressedKey;
        var menuIsRunning = true;

        var name = "";
        while (menuIsRunning)
        {
            Console.Clear();
            DisplayMenu();

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            pressedKey = keyInfo.Key;

            if (pressedKey == ConsoleKey.UpArrow)
            {
                ConsoleKeyUp();
            }
            else if (pressedKey == ConsoleKey.DownArrow)
            {
                ConsoleKeyDown();
            }
            else if (pressedKey == ConsoleKey.Enter)
            {
                name = MenuItems[SelectedIndex].Text;
                menuIsRunning = InvokeAction(ref name);
            }
        }

        return name;
    }

    private void ConsoleKeyUp()
    {
        SelectedIndex--;
        if (SelectedIndex < 0)
            SelectedIndex = MenuItems.Count - 1;
    }

    private void ConsoleKeyDown()
    {
        SelectedIndex++;
        if (SelectedIndex >= MenuItems.Count)
            SelectedIndex = 0;
    }

    protected bool InvokeAction(ref string name)
    {
        var menuIsRunning = true;
        switch (name)
        {
            case "Exit":
                menuIsRunning = false;
                break;
            case "Return to Main Menu":
                if (Level != EMenuLevel.First)
                {
                    menuIsRunning = false;
                }
                break;
            case "Back to Previous Menu":
                if (Level != EMenuLevel.First)
                {
                    menuIsRunning = false;
                }
                break;
            default:
                
                var result = MenuItems[SelectedIndex].MethodToRun?.Invoke();
                if (result == "Exit")
                {
                    menuIsRunning = false;
                }
                else if (result == "Return to Main Menu")
                {
                    if (Level != EMenuLevel.First)
                    {
                        menuIsRunning = false;
                    }
                }
                name = result;
                break;
        }

        return menuIsRunning;
    }
     

    // display menu
        // get user input
        // validate
        // execute choice
        // loop back to top
        //return "FOO";
    // maybe return the function name

    protected virtual void DisplayMenu()
    {

        int consoleWidth = Console.WindowWidth;
        int consoleHeight = Console.WindowHeight;

        int menuHeight = MenuItems.Count + 3;
        int topPadding = (consoleHeight - menuHeight) / 2;
        
        Console.SetCursorPosition(0, topPadding);


        WriteCentered(Title, consoleWidth);
        WriteCentered("-------------------------", consoleWidth);
        for(int i = 0; i < MenuItems.Count; i++)
        {
            string currentOption = MenuItems[i].Text;
            if (i == SelectedIndex)
            {
                
                Console.ForegroundColor = ConsoleColor.Black;
                Console.BackgroundColor = ConsoleColor.White;
                
            }
            
            WriteCentered($"<< {currentOption} >>", consoleWidth);
            Console.ResetColor();
        }
        WriteCentered("-------------------------", consoleWidth);
        
    }
    
    private void WriteCentered(string text, int consoleWidth)
    {
        int leftPadding = (consoleWidth - text.Length) / 2;
        if (leftPadding < 0) leftPadding = 0;

        Console.SetCursorPosition(leftPadding, Console.CursorTop);
        Console.WriteLine(text);
    }

    protected void DrawSelected()
    {
       Console.ForegroundColor = ConsoleColor.White;
    }
    
    protected void DrawNotSelected()
    {
        //Console.ForegroundColor = ConsoleColor.White;
    }
    
}