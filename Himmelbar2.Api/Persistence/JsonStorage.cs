using System.Text.Json;

namespace Himmelbar2.Api.Persistence;

public class JsonStorage
{
    public async Task SaveAsync<T>(string filepath, T data)
    {
        string json = JsonSerializer.Serialize(data);

        await File.WriteAllTextAsync(filepath, json);
    }

    public async Task<T?> LoadAsync<T>(string filepath)
    {
        if(!File.Exists(filepath))
        {
            return default;
        }

        string json = await File.ReadAllTextAsync(filepath);

        return JsonSerializer.Deserialize<T>(json);
    }
}