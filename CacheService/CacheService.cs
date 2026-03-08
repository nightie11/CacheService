namespace CacheService;

public sealed class CacheService
{
    private Dictionary<string, object> cache = new Dictionary<string, object>();

    public void Add(string key, object value)
    {
        cache.Add(key, value);
        Console.WriteLine($"Данные '{key}' добавлены.");
    }

    public object? Get(string key)
    {
        Console.WriteLine($"Значение по ключу '{key}': {cache[key]}");
        return cache[key];
    }
}