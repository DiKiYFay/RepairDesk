namespace RepairDesk.Core.Models;

public enum Role { Client, Master, Admin }

public class User
{
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public Role Role { get; set; }
    public string PasswordSalt { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}
