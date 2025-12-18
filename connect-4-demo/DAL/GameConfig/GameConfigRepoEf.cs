using System.Text.Json;
using BusinessLogicLayer;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class GameConfigRepoEf : IRepoGameConfig<GameConfig>
{
    private readonly AppDbContext _dbContext;
    public GameConfigRepoEf(AppDbContext dbContext)
    {
        _dbContext = dbContext;
 
    }
    
    public async Task<List<(string id, string description)>> ListAsync()
    {
        var items = await _dbContext.GameConfigs
            .OrderBy(x => x.Name)
            .ToListAsync();

        var result = new List<(string id, string description)>();

        foreach (var c in items)
        {
            var desc = string.IsNullOrWhiteSpace(c.Name) ? c.Id.ToString() : c.Name;
            result.Add((c.Id.ToString(), desc));
        }

        return result;
    }
    
    public async Task<string> SaveAsync(GameConfig data)
    {
        if (data.Id == Guid.Empty) data.Id = Guid.NewGuid();

        var existing = await _dbContext.GameConfigs.FirstOrDefaultAsync(x => x.Id == data.Id);

        if (existing == null)
        {
            _dbContext.GameConfigs.Add(data);
        }
        else
        {
            existing.BoardWidth = data.BoardWidth;
            existing.BoardHeight = data.BoardHeight;
            existing.WinCondition = data.WinCondition;
            existing.Name = data.Name;
            existing.Player1Type = data.Player1Type;
            existing.Player2Type = data.Player2Type;
        }

        await _dbContext.SaveChangesAsync();
        return data.Id.ToString();
    }

    public async Task<GameConfig> LoadAsync(string id)
    {
        var guid = Guid.Parse(id);

        var config = await _dbContext.GameConfigs.FirstOrDefaultAsync(x => x.Id == guid);
        if (config == null) throw new InvalidOperationException("Config not found: " + id);

        return config;
    }

    public async Task DeleteAsync(string id)
    {
        var guid = Guid.Parse(id);

        var config = await _dbContext.GameConfigs.FirstOrDefaultAsync(x => x.Id == guid);
        if (config == null) return;

        _dbContext.GameConfigs.Remove(config);
        await _dbContext.SaveChangesAsync();
    }
}
