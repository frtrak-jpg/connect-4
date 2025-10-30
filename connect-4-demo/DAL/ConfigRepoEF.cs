using BusinessLogicLayer;

namespace DAL;

public class ConfigRepoEF : IRepo<GameConfig>
{
    private readonly AppDbContext _dbContext;
    public ConfigRepoEF(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public List<string> List()
    {
        throw new NotImplementedException();
    }

    public string Save(GameConfig data, string? id)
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