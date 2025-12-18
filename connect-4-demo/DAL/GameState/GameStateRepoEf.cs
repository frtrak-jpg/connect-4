using System.Text.Json;
using BusinessLogicLayer;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class GameStateRepoEf : IRepoGameState<GameState>
{
    private readonly AppDbContext _dbContext;
    
    public GameStateRepoEf(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task <List<(string id, string description)>> ListAsync()
    {
        var items = await _dbContext.GameStates
            .Include(x => x.GameConfig)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
        
        var result = new List<(string id, string description)>();
        foreach (var g in items)
        {
            string desc;
            string isFinished = g.IsFinished ? "Finished" : "Unfinished";
            if (!string.IsNullOrWhiteSpace(g.GameName))
            {
                desc = $"{g.GameName}";
            }
            else
            {
                desc = g.CreatedAt.ToString("yyyy-MM-dd HH:mm");
            }
            result.Add((g.Id.ToString(), $"{desc} - {isFinished}"));
        }

        return result;
    }
    
    
    public async Task<string> SaveAsync(GameState domain, string? gameName, string? id)
    {
        Guid saveId = id == null ? Guid.NewGuid() : Guid.Parse(id);
        

        if (domain.GameConfig.Id == Guid.Empty)
            throw new InvalidOperationException("GameConfig.Id must be set before saving the game.");

        
        var config = await _dbContext.GameConfigs.FirstOrDefaultAsync(x => x.Id == domain.GameConfig.Id);
       
        if (config == null)
        {
            _dbContext.GameConfigs.Add(domain.GameConfig);
            await _dbContext.SaveChangesAsync();
            config = domain.GameConfig;
        }

        domain.GameConfig = config;
        
        var existing = await _dbContext.GameStates.FirstOrDefaultAsync(x => x.Id == saveId);

        var mappedData = GameStateMapper.ToData(saveId, domain, gameName);
        
        if (existing == null)
        {
            await _dbContext.GameStates.AddAsync(mappedData);
        }
        else
        {
            existing.CreatedAt = mappedData.CreatedAt;
            existing.GameConfigId = mappedData.GameConfigId;
            existing.GameName = mappedData.GameName;
            existing.GameType = mappedData.GameType;
            existing.LastMoveBy = mappedData.LastMoveBy;
            existing.IsFinished = mappedData.IsFinished;
            existing.Winner = mappedData.Winner;
            existing.Player1Name = mappedData.Player1Name;
            existing.Player2Name = mappedData.Player2Name;
            existing.BoardSnapShotsJson = mappedData.BoardSnapShotsJson;
        }

        await _dbContext.SaveChangesAsync();
        return saveId.ToString();

    }
    
    public async Task<GameState> LoadAsync(string id, int? moveCount)
    {
        var guid = Guid.Parse(id);
        
        var data = await  _dbContext.GameStates.Include(x => 
            x.GameConfig).FirstOrDefaultAsync(x => x.Id == guid);
        
        if (data == null)
            throw new InvalidOperationException("Game not found: " + id);
        
        return GameStateMapper.ToDomain(data, moveCount);
    }
    


    public async Task DeleteAsync(string id)
    {
        var guid = Guid.Parse(id);

        var entity = await _dbContext.GameStates.
            FirstOrDefaultAsync(x => x.Id == guid);
        if (entity == null) return;

        _dbContext.GameStates.Remove(entity);
        await _dbContext.SaveChangesAsync();
    }

    
    

}