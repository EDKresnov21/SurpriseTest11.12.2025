namespace ReflectionTask1;

public class Profile
{
    public string FullName { get; set; }
    public string City { get; set; }
    public string Phone { get; set; }
    public bool RecieveEmails { get; set; }
}

public class Differences
{
    public string PropertyName { get; set; }
    public string OldValue { get; set; }
    public string NewValue { get; set; }
}