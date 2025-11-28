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
    
    public Task<List<(string id, string description)>> ListAsync() 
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

        return Task.FromResult(result);
        //return result;
    }
    
    public string Save(GameState data)
    {
        // if the save already exists, we grab the file name, and update it
        // if it doesnt exist, we 
        string fileNameNoExt = data.CreatedAt.ToString("yyyyMMddHHmmss");

        if (!string.IsNullOrWhiteSpace(fileNameNoExt))
        {
            var gameState = Load(fileNameNoExt, null);
        }
        else
        {
            fileNameNoExt = $"{data.CreatedAt:yyyyMMddHHmmss}";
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

        var boardHistory = game.BoardSnapshots;
        
        if (!boardHistory.Any() && moveNumber != null)
        {
            game.BoardSnapshots = boardHistory.
                Take(moveNumber.Value + 1).ToList();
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

