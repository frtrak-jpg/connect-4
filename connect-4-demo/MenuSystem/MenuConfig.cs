using BusinessLogicLayer;

namespace MenuSystem;

public class MenuConfig : Menu
{
    private GameConfig _newConfig;
    private int _width;
    private int _height;
    private int _winCondition;
    private bool _pressedEdit;
    public MenuConfig(string title, EMenuLevel level) : base(title, level)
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
                    MenuItems[SelectedIndex].MethodToRun?.Invoke();
                    break;
            }
        }

        return _newConfig;
    }
    

    protected override void DisplayMenu()
    {
        Console.WriteLine(Title);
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