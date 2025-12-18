namespace MenuSystem;

public static class MenuBuilder
{
    public static Menu BuildListMenuStatic(List<(string id, string desc)> list, string title, EMenuLevel level)
    {
        var menu = new Menu(title, level);

        var items = list;
        
        if (items.Count == 0)
        {
            menu.AddMenuItem($"No {title}", () => { return null;});
            return menu;
        }

        foreach (var (id, desc) in items)
            menu.AddMenuItem(desc, () => { return new MenuResult(
                EMenuAction.Select, id);});

        return menu;
    }

  
}