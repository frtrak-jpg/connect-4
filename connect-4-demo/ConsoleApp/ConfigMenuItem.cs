namespace ConsoleApp;

public class ConfigMenuItem
{
    public string Name { get; set; } = default!;
    public int? Value { get; set; } = default!;
    public override string ToString() => $"{Name}";
}