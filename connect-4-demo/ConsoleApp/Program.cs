using BusinessLogicLayer;
using ConsoleApp;
using DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

var json = false;

if (!json)
{
    
    services.AddDbContext<AppDbContext>(opt =>
        opt.UseSqlite(GetConnectionString()));

    services.AddScoped<IRepoGameConfig<GameConfig>, GameConfigRepoEf>();
    services.AddScoped<IRepoGameState<GameState>, GameStateRepoEf>();
}
else
{
    services.AddSingleton<IRepoGameConfig<GameConfig>, GameConfigRepoJson>();
    services.AddSingleton<IRepoGameState<GameState>, GameStateRepoJson>();
}

var sp = services.BuildServiceProvider();

if (!json)
{
    using var scope = sp.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    /*try
    {
        Console.WriteLine("DB: starting migrate...");
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
        Console.WriteLine("DB: migrate done.");
    }
    catch (Exception ex)
    {
        Console.WriteLine("DB: migrate FAILED:");
        Console.WriteLine(ex);
        Console.WriteLine("Press any key...");
        Console.ReadKey();
        return;
    }*/
}


var baseMenu = new MainMenuController(sp);
baseMenu.Run();

string GetConnectionString()
{
    var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + Path.DirectorySeparatorChar;
    return $"Data Source={home}app.db;Cache=Shared";
}

AppDbContext GetDbContext()
{
    // ========================= DB STUFF ========================
    var homeDirectory = Environment.GetFolderPath
        (Environment.SpecialFolder.UserProfile) + Path.DirectorySeparatorChar;
  
// We are using SQLite
    var connectionString = $"Data Source={homeDirectory}app.db;Cache=Shared";

    var contextOptions = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlite(connectionString)
        .EnableDetailedErrors()
        .EnableSensitiveDataLogging()
        //.LogTo(Console.WriteLine)
        .Options;

    var dbContext = new AppDbContext(contextOptions);

    dbContext.Database.Migrate();
    
    return dbContext;
}
