using BusinessLogicLayer;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class ConfigRepoEF : IRepo<GameConfig>
{
    private readonly AppDbContext _dbContext;
    public ConfigRepoEF(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public List<(string id, string description)> List()
    {
        var res = new List<(string id, string description)>();
        foreach (var dbConf in _dbContext.GameConfigs)
        {
            res.Add(
                (
                    dbConf.Id.ToString(),
                    dbConf.Name
                )
            );
        }

        return res;
    }
    
    public async Task<List<(string id, string description)>> ListAsync()
    {
        var res = new List<(string id, string description)>();
        foreach (var dbConf in await _dbContext.GameConfigs.ToListAsync())
        {
            res.Add(
                (
                    dbConf.Id.ToString(),
                    dbConf.Name
                )
            );
        }

        return res;
    }
    
    public string Save(GameConfig data)
    {
        _dbContext.GameConfigs.Add(data);
        throw new NotImplementedException();
    }

    public GameConfig Load(string id)
    {
        _dbContext.GameConfigs.Load();
        throw new NotImplementedException();
    }

    public void Delete(string id)
    {
        _dbContext.GameConfigs.Remove(_dbContext.GameConfigs.Find(id));
        throw new NotImplementedException();
    }
}
