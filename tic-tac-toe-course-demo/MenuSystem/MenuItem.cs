namespace MenuSystem;

public class MenuItem
{
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
    
    public Action? Act { get; set; }
    public Func<string?> MethodToRun {get; set;}
    
    // thing that should happen....
    
    // exit retun to prev and return to main do not have actions
    
    
    public override string ToString() => $"{Key}) {Value}";
    
}

