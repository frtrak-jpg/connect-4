using System.Text.Json;
using BusinessLogicLayer;
using ConsoleUI;

namespace DAL;

public class ConfigRepoJson : IRepo<GameConfig>
{
    public List<string> List() 
    {
        var dir = FileSystemHelpers.GetConfigDirectory();
        var result = new List<string>();

        foreach (var fullFileName in Directory.EnumerateFiles(dir))
        {  
            var fileName = Path.GetFileName(fullFileName);
            if (!fileName.EndsWith(".json")) continue;
            result.Add(Path.GetFileNameWithoutExtension(fileName));
         }
        
        return result;
    }

    // TODO: what if ve just need to update already existing config (with file name change)
    public string Save(GameConfig data, string? id)
    {
        var fileNameNoExt = id ?? $"{data.Name} - {data.BoardWidth}x{data.BoardHeight} - win: {data.WinCondition}";
        
        if (id != null)                                   
        {
            // edit
        }
        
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
