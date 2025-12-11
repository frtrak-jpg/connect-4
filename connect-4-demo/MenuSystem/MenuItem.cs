namespace MenuSystem;

public class MenuItem
{
    public string Text { get; set; } = default!;
    public MenuItemType Type { get; set; } = default!;
    public Action? MethodToRun { get; set; } = default!;
    public override string ToString() => $"{Text}";
    
}


