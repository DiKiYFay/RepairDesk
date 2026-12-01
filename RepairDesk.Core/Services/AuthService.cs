using RepairDesk.Core.Models;

namespace RepairDesk.Core.Services;

public class AuthService(Workspace workspace)
{
    /// <summary>Повертає користувача або null, якщо пошта чи пароль неправильні.</summary>
    public User? Login(string email, string password)
    {
        var user = workspace.Data.Users.FirstOrDefault(
            u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
        return user is not null && PasswordHasher.Verify(password, user.PasswordSalt, user.PasswordHash)
            ? user
            : null;
    }
}
