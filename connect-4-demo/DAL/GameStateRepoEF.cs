/*using BusinessLogicLayer;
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
    
    public string Save(GameState data)
    {
        
    }
    
    public GameState Load(string id, int? moveCount)
    {
        throw new NotImplementedException();
    }

    public void Delete(string id)
    {
        throw new NotImplementedException();
    }
}*/