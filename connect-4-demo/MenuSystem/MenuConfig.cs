namespace MenuSystem;

public class MenuConfig : Menu
{
    private List<MenuItem> menuitems = new List<MenuItem>
    {
        new MenuItem()
        {
            Value = "Save",
        },
        new MenuItem()
        {
            Value = "Delete",
        }, 
        new MenuItem()
        {
            Value = "Change"
        }
        
    };
    public MenuConfig(string title, EMenuLevel level) : base(title, level)
    {
        Title = title;
        Level = level;
    }

    private void DisplayMenu()
    {
        Console.WriteLine(Title);
        Console.WriteLine("-------------------------");
        for (int i = 0; i < _menuItems.Count; i++)
        {
            string currentOption = _menuItems[i].Value;
            if (i == selectedIndex)
            {
                Console.ForegroundColor = ConsoleColor.Black;
                Console.BackgroundColor = ConsoleColor.White;
            }
            else
            {

                Console.ForegroundColor = ConsoleColor.White;
                Console.BackgroundColor = ConsoleColor.Black;

            }

            Console.Write($"<< {currentOption} >>");
        } // probably need to add . value

        Console.ResetColor();
        Console.WriteLine("-------------------------");
    }
}