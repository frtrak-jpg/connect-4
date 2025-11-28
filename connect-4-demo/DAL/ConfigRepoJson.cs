using System.Text.Json;
using BusinessLogicLayer;
using ConsoleUI;

namespace DAL;

public class ConfigRepoJson : IRepo<GameConfig>
{
    public List<(string id, string description)> List() 
    {
        var dir = FileSystemHelpers.GetConfigDirectory();
        var result = new List<(string id, string description)>();

        foreach (var fullFileName in Directory.EnumerateFiles(dir))
        {  
            var fileName = Path.GetFileName(fullFileName);
            if (!fileName.EndsWith(".json")) continue;
            result.Add(
                (
                    Path.GetFileName(fileName),
                    Path.GetFileNameWithoutExtension(fileName))
                );
         }
        return result;
    }

    public async Task<List<(string id, string description)>> ListAsync()
    {
        return List();
    }
    
    public string Save(GameConfig data)
    {
        var fileNameNoExt = $"{data.Name} - {data.BoardWidth}x{data.BoardHeight} - win: {data.WinCondition}";
        
        var jsonStr = JsonSerializer.Serialize(data);
        
        // TODO: sanitize data.Name, its unsafe to use it directly
        
        var fullFileName = FileSystemHelpers.GetConfigDirectory() + Path.DirectorySeparatorChar + fileNameNoExt + ".json";
        File.WriteAllText(fullFileName, jsonStr);
        return fileNameNoExt;
    }

    public GameConfig Load(string id)
    {
        var jsonFileName = FileSystemHelpers.GetConfigDirectory() + Path.DirectorySeparatorChar + id + ".json";
        var jsonText = File.ReadAllText(jsonFileName);
        var conf = JsonSerializer.Deserialize<GameConfig>(jsonText);

        return conf ?? throw new NullReferenceException("Json deserialization returned null. Data: " + jsonText);
    }

    public void Delete(string id)
    {
        var jsonFileName = FileSystemHelpers.GetConfigDirectory() + Path.DirectorySeparatorChar + id + ".json";
        if (File.Exists(jsonFileName))
        {
            File.Delete(jsonFileName);
        }
    }
}
