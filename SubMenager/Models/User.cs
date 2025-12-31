using System.Text.Json.Serialization;

namespace SubMenager.Models;

public enum SubscriptionType {Free,Standard,Premium}

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; }  = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Email { get; set; } = string.Empty;
    
    public List<Subscription> Subscriptions { get; set; } = new ();
}
public class Subscription
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    public int UserId { get; set; }
    [JsonIgnore]
    public User? User { get; set; }

    public SubscriptionType Type { get; set; }
}
