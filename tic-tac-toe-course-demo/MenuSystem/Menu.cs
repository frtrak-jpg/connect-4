using System.Linq.Expressions;

namespace MenuSystem;

public class Menu
{
    
    // 3 diff menu items: exit, back1, return
    
    // enum is a fixed collection list of values and the vals are numbers so internally enum is an integer
    // if u dont specify the values in enum then enum starts from 0 and etc
    
    public string Title { get; set; } = default!;
    public Dictionary<string, MenuItem> MenuItems { get; set; } = new();
    public EMenuLevel Level { get; set; } // we need to know how many items on which level
    // thats why its there ^ 
    
    
    public Menu(string title, EMenuLevel level)
    {
        Title = title;
        Level = level;

        switch (level) // checking through all levels
        {
            // levels of menu
            case EMenuLevel.First:
                MenuItems["x"] = new MenuItem() { Key = "x", Value = "Exit: X" };
                break;
            case EMenuLevel.Second:
                MenuItems["m"] = new MenuItem() { Key = "m", Value = "Return to Main Menu: M"};
                MenuItems["x"] = new MenuItem() { Key = "x", Value = "Exit: X"};
                break;
            case EMenuLevel.Deep:
                MenuItems["b"] = new MenuItem() { Key = "b", Value = "Back to Previous Menu: B"};
                MenuItems["m"] = new MenuItem() { Key = "m", Value = "Return to Main Menu: M"};
                MenuItems["x"] = new MenuItem() { Key = "x", Value = "Exit: X" };
                break;
        }
    }
    // maybe i should make the above menu items once and reference them throughout the code?
    
    public void AddMenuItem(string key, string value, Func<string> method)
    {

        if (MenuItems.ContainsKey(key))
        {
            throw new Exception($"The key {key} already exists");
        }
        
        MenuItems.Add(key, new MenuItem() { Key = key, Value = value, MethodToRun = method });
        
    }

    public string Run() // this will start my menu up and run it
    {
        Console.Clear(); // clearing console for more convenient usage

        var menuIsRunning = true;
        var userChoice = " ";

        do
        {
            DisplayMenu();
            Console.Write("Please, select an OPTION: ");

            string? userInput = Console.ReadLine();
            if (userInput == null)
            {
                Console.WriteLine("Invalid input");
                continue;
            }

            userChoice = userInput.Trim().ToLower();


            if (userChoice == "x" || userChoice == "m" || userChoice == "b")
            {
                menuIsRunning = false; // stops displaying the current // menu and moves to the other one

                switch (userChoice)
                {
                    case "x":
                        int integ = (int)Level - 1;
                        DisplayMenu();
                        // exit game. check levels first and then invoke exit on every level
                        // and then exit
                        break;
                    case "m":
                        // same thing here
                        break;
                    case "b":
                        // go to the previous level
                        break;
                }
            }
            else
            {
                // for new games etc
                if (MenuItems.ContainsKey(userChoice))
                {
                    var returnValueFromMethodToRun = MenuItems[userChoice].MethodToRun?.Invoke();

                    if (returnValueFromMethodToRun == "x")
                    {
                        menuIsRunning = false;
                        userChoice = "x";
                    }
                    else if (returnValueFromMethodToRun == "m" && Level != EMenuLevel.First)
                    {
                        menuIsRunning = false;
                        userChoice = "m";
                    }
                }
                else
                {
                    Console.WriteLine("Invalid option. Please try again.");
                }

            }
            Console.WriteLine();
        } while (menuIsRunning);

        return userChoice;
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
        foreach (var item in MenuItems.Values)
        {Console.WriteLine(item);} // probably need to add . value
    }

    private void CloseMenu()
    {
        
    }
    
    
}