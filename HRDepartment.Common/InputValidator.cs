using System.Text.RegularExpressions;

namespace HRDepartment.Common;

/// <summary>Общие проверки входных данных для WPF-клиента и сервера.</summary>
public static class InputValidator
{
    public static readonly string[] Educations =
        { "Среднее профессиональное", "Высшее", "Неоконченное высшее" };

    private static readonly Regex FullNameRegex = new(
        @"^[А-ЯЁа-яё]+(-[А-ЯЁа-яё]+)?( [А-ЯЁа-яё]+(-[А-ЯЁа-яё]+)?)+$", RegexOptions.Compiled);
    private static readonly Regex LoginRegex = new(@"^[A-Za-z0-9_.\-]+$", RegexOptions.Compiled);

    public static string NormalizePassport(string? value)
        => new string((value ?? "").Where(char.IsDigit).ToArray());

    public static bool IsValidPassport(string? value)
        => NormalizePassport(value).Length == 10;

    /// <summary>Приводит телефон к виду +7XXXXXXXXXX; при ошибке возвращает пустую строку.</summary>
    public static string NormalizePhone(string? value)
    {
        var digits = new string((value ?? "").Where(char.IsDigit).ToArray());
        if (digits.Length == 11 && (digits[0] == '7' || digits[0] == '8'))
            digits = digits.Substring(1);
        return digits.Length == 10 ? "+7" + digits : "";
    }

    public static bool IsValidPhone(string? value) => NormalizePhone(value).Length == 12;

    public static bool IsValidFullName(string? value)
        => !string.IsNullOrWhiteSpace(value) && FullNameRegex.IsMatch(value.Trim());

    public static bool IsAdult(DateTime birthDate)
        => birthDate.Date <= DateTime.Today.AddYears(-18);

    public static bool IsValidEducation(string? value)
        => value != null && Educations.Contains(value);

    public static bool IsValidLogin(string? value)
        => !string.IsNullOrEmpty(value) && value.Length >= 3 && LoginRegex.IsMatch(value);

    public static bool IsValidPassword(string? value)
        => !string.IsNullOrEmpty(value) && value.Length >= 6;
}
