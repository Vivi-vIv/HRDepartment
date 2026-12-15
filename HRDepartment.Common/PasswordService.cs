namespace HRDepartment.Common;

/// <summary>Хеширование и проверка паролей (BCrypt с солью).</summary>
public static class PasswordService
{
    public static string Hash(string password)
        => BCrypt.Net.BCrypt.HashPassword(password, 11);

    public static bool Verify(string password, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(password, hash); }
        catch { return false; }
    }
}
