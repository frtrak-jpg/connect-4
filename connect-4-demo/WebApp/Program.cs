using BusinessLogicLayer;
using DAL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

var homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
homeDirectory += Path.DirectorySeparatorChar;

connectionString = connectionString.Replace("<db_file>", $"{homeDirectory}app.db");

// the one below is using the web singleton. the lifetime of a web request: the req comes in,
// asks for the db, creates the db connection, and when we ask for more stuff, it's still the same db connection instance until the web request is completed
// and the connection is shut down, the html sent, etc

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// custom dependencies
// AddScoped - instance is created once for web request
// AddSingleton -  instance is created once
// AddTransient - new instance is created every time
// choose one: either EF based or file system based repoGameConfig


builder.Services.AddScoped<IRepoGameConfig<GameConfig>,GameConfigRepoEf>();
//builder.Services.AddScoped<IRepoGameState<GameState>, GameStateRepoJson>();
//builder.Services.AddScoped<IRepoGameConfig<GameConfig>,GameConfigRepoJson>();
builder.Services.AddScoped<IRepoGameState<GameState>, GameStateRepoEf>();
builder.Services.AddScoped<MultiplayerSessionRepoEf, MultiplayerSessionRepoEf>();

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.Run();