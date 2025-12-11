using DictionaryTaskOne;

namespace DictionaryTaskOne;

class Program
{
    public static Dictionary<string, object> ToDictionary(object Entry)
    {
        Dictionary<string, object> Result = new Dictionary<string, object>();
        foreach (var property in Entry.GetType().GetProperties())
        {
            Result.Add(property.Name, property.GetValue(Entry));
        }
        return Result;
    }
    
    static void Main(string[] args)
    {
        var entry = new LogEntry
        {
            Id = 100,
            Message = "Hello World",
            CreatedOn = new DateTime(2019, 1, 1, 14, 30, 0),
            UserName = "John Doe",
        };
        
        var dict = ToDictionary(entry);
        
        foreach (var item in dict)
        {
            Console.WriteLine(item.Key + " = " + item.Value);
        }
    }
}