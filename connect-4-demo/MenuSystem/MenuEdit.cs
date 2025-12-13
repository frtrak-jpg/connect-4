using BusinessLogicLayer;

namespace MenuSystem;

public class MenuEdit : MenuCreateConfig
{
    public MenuEdit(string title, EMenuLevel level, GameConfig configToEdit) : base(title, level)
    {
        // load this config from the db
    }
    
    
}