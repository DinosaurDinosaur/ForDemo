using System.Security.Cryptography;
using System.Text;

namespace IssueManagement.Services;

/// <summary>SHA-256 + 隨機鹽值；雜湊格式：{saltBase64}:{hashBase64}</summary>
public static class PasswordHasher
{
    private const int SaltSize = 16; // 128-bit salt

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = ComputeHash(password, salt);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string storedHash)
    {
        var parts = storedHash.Split(':', 2);
        if (parts.Length != 2) return false;

        try
        {
            var salt = Convert.FromBase64String(parts[0]);
            var expectedHash = Convert.FromBase64String(parts[1]);
            var actualHash = ComputeHash(password, salt);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false; // 舊版佔位字串（如 "N/A-HARDCODED-LOGIN"）不是合法 Base64，直接視為驗證失敗
        }
    }

    private static byte[] ComputeHash(string password, byte[] salt)
    {
        var combined = new byte[salt.Length + Encoding.UTF8.GetByteCount(password)];
        Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
        Encoding.UTF8.GetBytes(password, 0, password.Length, combined, salt.Length);
        return SHA256.HashData(combined);
    }
}
