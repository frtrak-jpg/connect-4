/*using System.Text.Json;
using BusinessLogicLayer;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class GameStateRepoEF : IRepoGameState<GameState>
{
    private readonly AppDbContext _dbContext;
    
    public GameStateRepoEF(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public List<(string id, string description)> List()
    {
        var res = new List<(string id, string description)>();
        
        foreach (var dbGames in _dbContext.GameStates)
        {
            res.Add(
                (
                )
            );
        }

        return res;
    }
    
    public async Task<Guid> SaveNewAsync(GameState data)
    {
        // сериализуем ВСЮ историю досок целиком
        string boardsJson = JsonSerializer.Serialize(data.BoardSnapshots);

        var entity = new GameStateData
        {
            Id = data.Id,
            CreatedAt = data.CreatedAt,
            GameConfig = data.GameConfig,
            GameType = data.GameType,
            MoveBy = data.MoveBy,
            IsFinished = data.IsFinished,
            Winner = data.Winner,
            BoardSnapShotsJson = boardsJson
        };

        _dbContext.GameStates.Add(entity);
        await _dbContext.SaveChangesAsync();

        return entity.Id;
    }

    public async Task UpdateAsync(GameState data)
    {
        _dbContext.GameStates.Update(data);
        await _dbContext.SaveChangesAsync();
    }
    
    public async Task<GameState?> LoadAsync(Guid id)
    {
        var entity = await _dbContext.GameStates
            .FirstOrDefaultAsync(g => g.Id == id);

        if (entity == null) return null;

        var snapshots = JsonSerializer.Deserialize<List<ECellState[][]>>(
            entity.BoardSnapshotsJson
            
            
        ) ?? new List<ECellState[][]>();

        var gameState = new GameState(entity.GameConfig, JsonArrayHelper.ToGameboard(snapshots.Last()))
        {
            Id = entity.Id,
            CreatedAt = entity.CreatedAt,
            GameType = entity.GameType,
            MoveBy = entity.MoveBy,
            IsFinished = entity.IsFinished,
            Winner = entity.Winner,
            BoardSnapshots = snapshots
        };

        return gameState;
    }


    public void Delete(string id)
    {
        throw new NotImplementedException();
    }
    
    public async Task<GameState?> GetByIdAsync(int id)
    {
        return await _dbContext.GameStates
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<List<GameState>> GetAllAsync()
    {
        return await _dbContext.GameStates
            .OrderByDescending(g => g.CreatedAt)
            .ToListAsync();
    }

}*/