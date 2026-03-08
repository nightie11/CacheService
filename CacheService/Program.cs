namespace CacheService;

public class Program
{
    public static void Main()
    {
        CacheService cache = new CacheService();
        Console.WriteLine("Добавляем данные в кэш через первую ссылку...");
        string ConnectionString = "Server=.;Database=CacheDB";
        string ApiKey = "XYZ12345ABC";
        cache.Add("ConnectionString", ConnectionString);
        cache.Add("ApiKey", ApiKey);
        
        Console.WriteLine("\nПолучаем данные из кэша через ВТОРУЮ ссылку...");
        string ConnectionString2 = cache.Get("ConnectionString").ToString();
        string ApiKey2 = cache.Get("ApiKey").ToString();
        
        Console.WriteLine("\nПроверяем, что обе переменные ссылаются на один объект...");
        Console.WriteLine(ReferenceEquals(ConnectionString, ConnectionString2));
        Console.WriteLine(ReferenceEquals(ApiKey, ApiKey2));
    }
}