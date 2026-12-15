using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace HRDepartment.Wpf.Services;

public enum MaskKind { FullName, Phone, Passport, Login, Digits }

/// <summary>Маски ввода для текстовых полей: недопустимые символы блокируются.</summary>
public static class InputMasks
{
    private static readonly Regex FullNameRx = new(@"^[А-Яа-яЁё\- ]*$");
    private static readonly Regex LoginRx = new(@"^[A-Za-z0-9_.\-]*$");
    private static readonly Regex DigitsRx = new(@"^[0-9]*$");

    public static void Attach(TextBox box, MaskKind kind)
    {
        switch (kind)
        {
            case MaskKind.Phone:
                AttachFormatted(box, FormatPhoneInput);
                break;
            case MaskKind.Passport:
                AttachFormatted(box, FormatPassport);
                break;
            case MaskKind.FullName:
                AttachFiltered(box, FullNameRx);
                break;
            case MaskKind.Login:
                AttachFiltered(box, LoginRx);
                break;
            default:
                AttachFiltered(box, DigitsRx);
                break;
        }
    }

    private static void AttachFiltered(TextBox box, Regex rx)
    {
        box.PreviewTextInput += (s, e) =>
        {
            var proposed = box.Text.Remove(box.SelectionStart, box.SelectionLength)
                                   .Insert(box.SelectionStart, e.Text);
            e.Handled = !rx.IsMatch(proposed);
        };
        DataObject.AddPastingHandler(box, (s, e) =>
        {
            if (e.DataObject.GetData(DataFormats.UnicodeText) is not string pasted)
            {
                e.CancelCommand();
                return;
            }
            var proposed = box.Text.Remove(box.SelectionStart, box.SelectionLength)
                                   .Insert(box.SelectionStart, pasted);
            if (!rx.IsMatch(proposed)) e.CancelCommand();
        });
    }

    private static void AttachFormatted(TextBox box, Func<string, string> formatter)
    {
        var busy = false;
        box.PreviewTextInput += (s, e) => e.Handled = !e.Text.All(char.IsDigit);
        box.TextChanged += (s, e) =>
        {
            if (busy) return;
            busy = true;
            var formatted = formatter(box.Text);
            if (formatted != box.Text)
            {
                box.Text = formatted;
                box.CaretIndex = formatted.Length;
            }
            busy = false;
        };
    }

    private static string Digits(string? value) => new string((value ?? "").Where(char.IsDigit).ToArray());

    /// <summary>Формат при вводе: первая цифра 7 или 8 (код страны) отбрасывается.</summary>
    private static string FormatPhoneInput(string text)
    {
        var d = Digits(text);
        if (d.Length > 0 && (d[0] == '7' || d[0] == '8')) d = d.Substring(1);
        if (d.Length > 10) d = d.Substring(0, 10);
        return BuildPhone(d);
    }

    /// <summary>Форматирует сохранённый номер +7XXXXXXXXXX для показа.</summary>
    public static string FormatPhone(string? stored)
    {
        var d = Digits(stored);
        if (d.Length == 11) d = d.Substring(1);
        return d.Length == 10 ? BuildPhone(d) : (stored ?? "");
    }

    private static string BuildPhone(string d)
    {
        if (d.Length == 0) return "";
        var s = "+7 (" + d.Substring(0, Math.Min(3, d.Length));
        if (d.Length >= 3) s += ")";
        if (d.Length > 3) s += " " + d.Substring(3, Math.Min(3, d.Length - 3));
        if (d.Length > 6) s += "-" + d.Substring(6, Math.Min(2, d.Length - 6));
        if (d.Length > 8) s += "-" + d.Substring(8);
        return s;
    }

    public static string FormatPassport(string? text)
    {
        var d = Digits(text);
        if (d.Length > 10) d = d.Substring(0, 10);
        return d.Length > 4 ? d.Substring(0, 4) + "-" + d.Substring(4) : d;
    }
}
