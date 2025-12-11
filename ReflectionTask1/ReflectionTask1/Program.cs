using ReflectionTask1;

namespace ReflectionTask1;

class Program
{
    public static List<Differences> GetDifferences<T>(T oldValue, T newValue)
    {
        List<Differences> differences = new List<Differences>();
        foreach (var property in typeof(T).GetProperties())
        {
            Differences temp = new Differences();
            temp.PropertyName = property.Name;
            temp.OldValue = property.GetValue(oldValue).ToString();
            temp.NewValue = property.GetValue(newValue).ToString();
            if (!Equals(temp.OldValue, temp.NewValue))
            {
                differences.Add(temp);
            }
        }
        return differences;
    }
    
    static void Main(string[] args)
    {
        var oldProfile = new Profile
        {
            FullName = "Kaloyan Dinev",
            City = "MR",
            Phone = "321",
            RecieveEmails = true
        };
        var newProfile = new Profile
        {
            FullName = "Kaloyan Dinev",
            City = "Sofia",
            Phone = "123",
            RecieveEmails = false
        };
        
        List<Differences> differences = GetDifferences(oldProfile, newProfile);
        
        foreach (var difference in differences)
        {
            Console.Write("Property is [");
            Console.Write(difference.PropertyName);
            Console.Write("], the old value was [");
            Console.Write(difference.OldValue);
            Console.Write("] and the new value is [");
            Console.Write(difference.NewValue);
            Console.WriteLine("]");
        }
    }
}