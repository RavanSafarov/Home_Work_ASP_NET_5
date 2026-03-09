using Microsoft.AspNetCore.Identity;

namespace Home_Work_3_ASPNET.Models;

public class User : IdentityUser
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<Customer> Customers { get; set; } = new();
}