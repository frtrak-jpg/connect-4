using System.Text.Json;
using BLL;

namespace DataAccessLayer;

public class ConfigRepoJson : IRepository<GameConfig>
{
    public List<string> List()
    {
        throw new NotImplementedException();
    }

    public string Save(GameConfig data)
    {
        // data -> json
        // save the data
        // filename
        // file location
        // TODO sanitize data.Name, its unsafe to use directly
        var jsonString = JsonSerializer.Serialize(data);
        var fileName = $"{data.Name} - {data.BoardWidth}x{data.BoardHeight} - win: {data.WinCondition}"
                       + "json";
        
        return fileName; //as id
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