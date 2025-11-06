using System.Runtime.InteropServices;
using System.Text.Json;
using BusinessLogicLayer;


namespace DAL;

public class GameStateRepoJson : IRepo<GameState>
{
    
    public List<(string id, string description)> List() 
    {
        var dir = FileSystemHelpers.GetGameDirectory();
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
    
    public string Save(GameState data)
    {
        
        string fileNameNoExt;

        if (!string.IsNullOrWhiteSpace(id))
        {
            
            fileNameNoExt = id;

            var gameSt = Load(id);
        }
        else
        {
            fileNameNoExt = $"{data.CreatedAt:yyyyMMdd_HHmmss}";
        }

        var fullFileName = FileSystemHelpers.GetGameDirectory() + Path.DirectorySeparatorChar + fileNameNoExt + ".json";
        var jsonStr = JsonSerializer.Serialize(data);
        File.WriteAllText(fullFileName, jsonStr);
        return fileNameNoExt;
    }

    public GameState Load(string id)
    {
        throw new NotImplementedException();
    }

    public GameState Load(string id, int? moveNumber)
    {
        var jsonFileName = FileSystemHelpers.GetGameDirectory() + Path.DirectorySeparatorChar + id + ".json";
        var jsonText = File.ReadAllText(jsonFileName);
        var game = JsonSerializer.Deserialize<GameState>(jsonText);

        if (game == null)
            throw new NullReferenceException("Json deserialization returned null. Data: " + jsonText);
        
        if (moveNumber.HasValue && game.Moves != null)
        {
            game.Moves = game.Moves.Take(moveNumber.Value).ToList();
        }
        return game;
        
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

