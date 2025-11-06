using BusinessLogicLayer;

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

    public string Save(GameConfig data)
    {
        throw new NotImplementedException();
    }

    public GameConfig Load(string id)
    {
        throw new NotImplementedException();
    }

    public void Delete(string id)
    {
        throw new NotImplementedException();
    }
}
