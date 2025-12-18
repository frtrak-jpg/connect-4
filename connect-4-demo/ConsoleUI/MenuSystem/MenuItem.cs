namespace MenuSystem;

public class MenuItem
{
    public string Text { get; set; } = default!;
    public EMenuAction Action { get; set; }
    public string? Value { get; set; } = default!;

    public Func<MenuResult?>? MethodToRun { get; set; } = default!;
    public override string ToString() => $"{Text}";
    
}

public record MenuResult(EMenuAction Action, string? Value = null);
