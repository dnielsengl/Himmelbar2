using System.Text.Json;

namespace Himmelbar2.Api.Persistence;

public class JsonStorage
{
    private readonly SemaphoreSlim _semaphore = new(1,1);
    public async Task SaveAsync<T>(string filepath, T data)
    {
        await _semaphore.WaitAsync();

        try
        {
            string json = JsonSerializer.Serialize(data);

            await File.WriteAllTextAsync(filepath, json);
        }
        
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<T?> LoadAsync<T>(string filepath)
    {
        await _semaphore.WaitAsync();
        
        try
        {
            if (!File.Exists(filepath))
            {
                return default;
            }

            string json = await File.ReadAllTextAsync(filepath);

            return JsonSerializer.Deserialize<T>(json);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}