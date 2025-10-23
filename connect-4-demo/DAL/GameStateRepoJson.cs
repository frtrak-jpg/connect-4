using System.Runtime.InteropServices;
using System.Text.Json;
using BusinessLogicLayer;


namespace DAL;

public class GameStateRepoJson : IRepo<GameState>
{
    
    public List<string> List() 
    {
        var dir = FileSystemHelpers.GetGameDirectory();
        var result = new List<string>();

        foreach (var fullFileName in Directory.EnumerateFiles(dir))
        {  
            var fileName = Path.GetFileName(fullFileName);
            if (!fileName.EndsWith(".json")) continue;
            result.Add(Path.GetFileNameWithoutExtension(fileName));
        }

        return result;
    }
    
    public string Save(GameState data)
    {
        var jsonStr = JsonSerializer.Serialize(data);

        // TODO: sanitize data.Name, its unsafe to use it directly
        var fileName = $"{DateTime.Now:yyyyMMdd_hhmmss}.json";
        var fullFileName = FileSystemHelpers.GetGameDirectory() + Path.DirectorySeparatorChar + fileName;
        File.WriteAllText(fullFileName, jsonStr);
        return fileName;
    }

    public GameState Load(string id)
    {
        throw new NotImplementedException();
    }

    public GameState Load(string id, [ Optional ]int moveNumber)
    {
        var jsonFileName = FileSystemHelpers.GetGameDirectory() + Path.DirectorySeparatorChar + id + ".json";
        var jsonText = File.ReadAllText(jsonFileName);
        var game = JsonSerializer.Deserialize<GameState>(jsonText);

        return game ?? throw new NullReferenceException("Json deserialization returned null. Data: " + jsonText);
    }

    public void Delete(string id)
    {
        var jsonFileName = FileSystemHelpers.GetGameDirectory() + Path.DirectorySeparatorChar + id + ".json";
        if (File.Exists(jsonFileName))
        {
            File.Delete(jsonFileName);
        }
    }
}

