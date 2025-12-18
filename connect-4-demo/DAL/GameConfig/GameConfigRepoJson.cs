using System.Text.Json;
using BusinessLogicLayer;

namespace DAL;

public class GameConfigRepoJson : IRepoGameConfig<GameConfig>
{
    private string _configDir;
    public GameConfigRepoJson()
    {
        _configDir = FileSystemHelpers.GetConfigDirectory();
    }
    public Task<List<(string id, string description)>> ListAsync()
    {
        var result = new List<(string id, string description)>();

        foreach (var fullFileName in Directory.EnumerateFiles(_configDir, "*.json"))
        {
            var id = Path.GetFileNameWithoutExtension(fullFileName);
            var desc = id;
            
            try
            {
                var json = File.ReadAllText(fullFileName);
                var conf = JsonSerializer.Deserialize<GameConfig>(json);

                if (conf != null && !string.IsNullOrWhiteSpace(conf.Name))
                {
                    desc = conf.Name;
                }
            }
            catch 
            {
                Console.WriteLine($"{fullFileName} is not a valid config file.");
            }

            result.Add((id, desc));
        }

        return Task.FromResult(result);
    }
    
    public async Task<string> SaveAsync(GameConfig data)
    {
        if (data.Id == Guid.Empty) data.Id = Guid.NewGuid();

        var id = data.Id.ToString();
        var path = Path.Combine(_configDir, id + ".json");

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(path, json);

        return id;
    }

    public async Task<GameConfig> LoadAsync(string id)
    {
        var path = Path.Combine(_configDir, id + ".json");
        var jsonText = await File.ReadAllTextAsync(path);
        var conf = JsonSerializer.Deserialize<GameConfig>(jsonText);

        return conf ?? throw new NullReferenceException("Json deserialization returned null. Data: " + jsonText);
    }

    public Task DeleteAsync(string id)
    {
        var path = Path.Combine(_configDir, id + ".json");
        if (File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }
}
