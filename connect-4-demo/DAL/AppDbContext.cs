using BusinessLogicLayer;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class AppDbContext : DbContext
{
    public DbSet<GameConfig> GameConfigs { get; set; }
    public DbSet<GameStateData> GameStates { get; set; }
    public DbSet<MultiplayerSession> MultiplayerSessions { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<MultiplayerSession>()
            .HasIndex(x => x.JoinToken)
            .IsUnique();

        modelBuilder.Entity<MultiplayerSession>()
            .HasIndex(x => x.GameStateId);

        foreach (var relationship in modelBuilder.Model
                     .GetEntityTypes()
                     .Where(e => !e.IsOwned())
                     .SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}