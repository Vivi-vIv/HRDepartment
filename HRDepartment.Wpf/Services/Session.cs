namespace HRDepartment.Wpf.Services;

public static class Session
{
    public static string? Token { get; set; }
    public static string Login { get; set; } = "";
    public static string Role { get; set; } = "";

    public static bool IsAdmin => Role == "Администратор";
    public static bool IsHr => Role == "Администратор" || Role == "Кадровик";

    public static void Clear()
    {
        Token = null;
        Login = "";
        Role = "";
    }
}
