using System.Security.Cryptography;

namespace RepairDesk.Core.Services;

public static class PasswordHasher
{
    private const int Iterations = 100_000;

    public static (string Salt, string Hash) Create(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        return (Convert.ToBase64String(salt), Convert.ToBase64String(Derive(password, salt)));
    }

    public static bool Verify(string password, string salt, string hash) =>
        CryptographicOperations.FixedTimeEquals(
            Derive(password, Convert.FromBase64String(salt)), Convert.FromBase64String(hash));

    private static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
}
