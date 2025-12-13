namespace MenuSystem;

public class MenuItem
{
    public string Text { get; set; } = default!;
    public int? Value { get; set; } = default!;
    public Func<string>? MethodToRun { get; set; } = default!;
    public override string ToString() => $"{Text}";
    
}


