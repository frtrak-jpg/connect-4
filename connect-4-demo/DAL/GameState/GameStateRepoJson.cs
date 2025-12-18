using System.Runtime.InteropServices;
using System.Text.Json;
using BusinessLogicLayer;


namespace DAL;

public class GameStateRepoJson : IRepoGameState<GameState>
{
    private string _gameDirectory;

    public GameStateRepoJson()
    {
       _gameDirectory = FileSystemHelpers.GetGameDirectory();
    }
    
    public Task<List<(string id, string description)>> ListAsync()
    {
  
        var result = new List<(string id, string description)>();

        foreach (var fullFileName in Directory.EnumerateFiles(_gameDirectory, "*.json"))
        {  
            var id = Path.GetFileNameWithoutExtension(fullFileName);

            string desc = "No Name";
            string isFinished = "No Data";
            try
            {
                var json = File.ReadAllText(fullFileName);
                var data = JsonSerializer.Deserialize<GameStateData>(json);

                if (data != null)
                {
                    isFinished = data.IsFinished ? "Finished" : "Unfinished";
                    if (!string.IsNullOrWhiteSpace(data.GameName))
                    {
                        desc = data.GameName!;
                    }
                    else
                    {
                        desc = data.CreatedAt.ToString("yyyy-MM-dd HH:mm");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to read save file '{fullFileName}': {ex.Message}");
            }


            result.Add((id, $"{desc} - {isFinished}"));
        }

        return Task.FromResult(result);
    }
    
    
    public async Task<string> SaveAsync(GameState domain, string? gameName, string? id)
    {
        Guid saveId = id == null ? Guid.NewGuid() : Guid.Parse(id);
    
        if (domain.GameConfig.Id == Guid.Empty)
            throw new InvalidOperationException("GameConfig.Id must be set before saving the game.");

        
        var data = GameStateMapper.ToData(saveId, domain, gameName);
        string fileNameNoExt = saveId.ToString();
        
        string fullFileName = Path.Combine(_gameDirectory, fileNameNoExt + ".json");
        
        string jsonStr = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        
        await File.WriteAllTextAsync(fullFileName, jsonStr);

        return fileNameNoExt;
    }
    

    public async Task<GameState> LoadAsync(string id, int? moveCount)
    {
        var path = Path.Combine(_gameDirectory, id + ".json");
        var jsonText = await File.ReadAllTextAsync(path);
        var data = JsonSerializer.Deserialize<GameStateData>(jsonText);

        if (data == null)
            throw new NullReferenceException("Json deserialization returned null. Data: " + jsonText);

        return GameStateMapper.ToDomain(data, moveCount);
    }

    public Task DeleteAsync(string id)
    {
        var path = Path.Combine(_gameDirectory, id + ".json");
        if (File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }
}

