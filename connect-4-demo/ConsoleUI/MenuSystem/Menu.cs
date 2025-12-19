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
                MenuItems.Add(new MenuItem() { Text = "Exit", Action = EMenuAction.Exit});
                break;
            case EMenuLevel.Second:
                MenuItems.Add(new MenuItem() { Text = "Return to Main Menu", Action = EMenuAction.MainMenu});
                MenuItems.Add(new MenuItem() { Text = "Exit", Action = EMenuAction.Exit});
                break;
            case EMenuLevel.Deep:
                MenuItems.Add(new MenuItem() { Text = "Back to Previous Menu", Action = EMenuAction.Back});
                MenuItems.Add(new MenuItem() { Text = "Return to Main Menu", Action =  EMenuAction.MainMenu});
                MenuItems.Add(new MenuItem() { Text = "Exit",  Action = EMenuAction.Exit});
                break;
        }

        SelectedIndex = 0;
    }
    // maybe I should make the above menu items once and reference them throughout the code?
    
    public void AddMenuItem(string value, Func<MenuResult?>? method)
    {
        // foreach (var item in MenuItems)
        // {
        //     if (value == item.Text)
        //     {
        //         throw new Exception($"This menu item already exists");
        //     }
        // }
        MenuItems.Insert(0, new MenuItem() { Text = value, 
            Action = EMenuAction.Select,
            MethodToRun= method });

    }
    

    public MenuResult? Run()
    {
        
        ConsoleKey pressedKey;
        var menuIsRunning = true;
        var menuResult = new MenuResult(EMenuAction.None, "");
        
        while (menuIsRunning)
        {
            Console.Clear();
            DisplayMenu();

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            pressedKey = keyInfo.Key;
            
            
            if (pressedKey == ConsoleKey.UpArrow || pressedKey == ConsoleKey.W)
            {
                ConsoleKeyUp();
                continue;
            }
            
            if (pressedKey == ConsoleKey.DownArrow ||  pressedKey == ConsoleKey.S)
            {
                ConsoleKeyDown();
                continue;
            }
            
            
            if (pressedKey == ConsoleKey.Enter)
            {
                var item = MenuItems[SelectedIndex];
                
                switch (item.Action)
                {
                    case EMenuAction.Exit:
                        menuResult = new MenuResult(EMenuAction.Exit);
                        menuIsRunning = false;
                        break;
                    case EMenuAction.MainMenu:
                        if (Level != EMenuLevel.First)
                        {
                            menuIsRunning = false;
                            menuResult = new MenuResult(EMenuAction.MainMenu);
                        }
                        break;
                    case EMenuAction.Back:
                        if (Level != EMenuLevel.First)
                        {
                            menuIsRunning = false;
                            menuResult = new MenuResult(EMenuAction.Back);
                        }
                        break;
                    case EMenuAction.None:
                        continue;
                    default:
                        
                        var result = item.MethodToRun?.Invoke();
                        if (result == null)
                        {
                            return null;
                        }

                        if (result.Action == EMenuAction.None)
                        {
                             if (!string.IsNullOrWhiteSpace(result.Value))
                            {
                                MenuItems[SelectedIndex].Text = result.Value;
                            }
                            continue;
                        }

                        

                        if (result.Action == EMenuAction.Select || result.Action == EMenuAction.Delete)
                        {
                            menuIsRunning = false;
                            menuResult = result;
                        }

                        if (result.Action == EMenuAction.Exit)
                        {
                            menuIsRunning = false;
                            menuResult = new MenuResult(EMenuAction.Exit);
                        }

                        if (result.Action == EMenuAction.MainMenu)
                        {
                            if (Level != EMenuLevel.First)
                            {
                                menuIsRunning = false;
                            }
                            menuResult = new MenuResult(EMenuAction.MainMenu);
                        }

                        if (result.Action == EMenuAction.Back)
                        {
                            menuResult = result;
                        }
                        break;
                       
                }
            }
        }

        return menuResult;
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
     

    // display menu
        // get user input
        // validate
        // execute choice
        // loop back to top
        //return "FOO";
    // maybe return the function name

    public void EraseMenuItems()
    {
        MenuItems.Clear();
    }

    protected virtual void DisplayMenu()
    {

        int consoleWidth = Console.WindowWidth;
        int consoleHeight = Console.WindowHeight;

        int menuHeight = MenuItems.Count + 3;
        int topPadding = (consoleHeight - menuHeight) / 2;
        
        if (topPadding < 0) topPadding = 0;
        
        Console.SetCursorPosition(0, topPadding);

        
        WriteCentered(Title, consoleWidth);
        WriteCentered("-------------------------", consoleWidth);
        for(int i = 0; i < MenuItems.Count; i++)
        {
            MenuItem currentItem = MenuItems[i];
            if (i == SelectedIndex)
            {
                
                Console.ForegroundColor = ConsoleColor.Black;
                Console.BackgroundColor = ConsoleColor.White;
                
            }
            
            WriteCentered($"{GetMenuItemString(currentItem)}", consoleWidth);
            Console.ResetColor();
        }
        WriteCentered("-------------------------", consoleWidth);
        
    }

    protected virtual string GetMenuItemString(MenuItem item)
    {
        string currentOption = item.Text;
        return $"<< {currentOption} >>";
    }
    
    private void WriteCentered(string text, int consoleWidth)
    {
        int leftPadding = (consoleWidth - text.Length) / 2;
        if (leftPadding < 0) leftPadding = 0;

        Console.SetCursorPosition(leftPadding, Console.CursorTop);
        if (Level ==  EMenuLevel.First && text == Title) WriteColored(text);
        else Console.WriteLine(text);
    }

    private void WriteColored(string text)
    {
        for (int i = 0;  i < text.Length; i++)
        {
            if (i % 2 == 0) Console.ForegroundColor = ConsoleColor.Red;
            else Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(text[i]);
        }
        Console.WriteLine();
        Console.ResetColor();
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