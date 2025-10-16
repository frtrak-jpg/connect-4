using System.Linq.Expressions;

namespace MenuSystem;

public class Menu
{
    
    // 3 diff menu items: exit, back1, return
    
    // enum is a fixed collection list of values and the vals are numbers so internally enum is an integer
    // if u don't specify the values in enum then enum starts from 0 and etc
    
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
    // maybe I should make the above menu items once and reference them throughout the code?
    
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

        var menuIsRunning = true;
        var userChoice = " ";

        do
        {
            Console.Clear();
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
                // TODO:need to make it all function and if smth is not there then dont invoke
                switch (userChoice)
                {
                    case "x":
                        menuIsRunning = false;
                        break;
                    case "m":
                        if (Level == EMenuLevel.First){Console.WriteLine("The main menu is already here.");}
                        else {menuIsRunning = false;}
                        break;
                    case "b":
                        if (Level == EMenuLevel.First) {Console.WriteLine("Cannot go back a level.");}
                        else {menuIsRunning = false;}
                        break;
                }
            }
            else
            {
                // for everything besides exit, return and return to main
                if (MenuItems.ContainsKey(userChoice)) // check if menu items has the key
                {
                    var returnValueFromMethodToRun = MenuItems[userChoice].MethodToRun?.Invoke();
                    // invokes run^ and the next menu starts running
                    
                    if (returnValueFromMethodToRun == "x") // if we got and x then we exit to the menu before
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

    
    
    /*public string Runn() // this will start my menu up and run it
    {
        var menuIsRunning = true;
        var userChoice = " ";

        do
        {
            Console.Clear();
            DisplayMenu();
            Console.Write("Please, select an OPTION: ");

            string? userInput = Console.ReadLine();
            
            if (userInput == null)
            {
                Console.WriteLine("Invalid input");
                continue;
            }
            
            userChoice = userInput.Trim().ToLower();
            
            if (MenuItems.ContainsKey(userChoice))
            {
                var returnValueFromMethodToRun = MenuItems[userChoice].MethodToRun?.Invoke();
                // need to find get a list of keys 
            }


            if (userChoice == "x" || userChoice == "m" || userChoice == "b")
            {
                
                switch (userChoice)
                {
                    case "x":
                        return userChoice;
                        break;
                    case "m":
                        if (Level == EMenuLevel.First){Console.WriteLine("The main menu is already here.");}
                        else {return userChoice;}
                        break;
                    case "b":
                        if (Level == EMenuLevel.First) {Console.WriteLine("Cannot go back a level.");}
                        else {return userChoice;}
                        break;
                }
            }
            else
            {
                // for everything besides exit, return and return to main
                if (MenuItems.ContainsKey(userChoice)) // check if menu items has the key
                {
                    var returnValueFromMethodToRun = MenuItems[userChoice].MethodToRun?.Invoke();
                    // invokes run^ and the next menu starts running
                    
                    if (returnValueFromMethodToRun == "x") // if we got and x then we exit to the menu before
                    {
      
                        userChoice = "x";
                    }
                    else if (returnValueFromMethodToRun == "m" && Level != EMenuLevel.First)
                    {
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
    }*/
    
    
}