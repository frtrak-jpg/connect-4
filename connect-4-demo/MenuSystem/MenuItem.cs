namespace MenuSystem;

public class MenuItem
{
    public string Value { get; set; } = default!;
    public Action MethodToRun { get; set; } = default!;
    public override string ToString() => $"{Value}";

    
}

