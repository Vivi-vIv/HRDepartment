using System.Windows;
using HRDepartment.Wpf.Models;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class PositionEditWindow : Window
{
    private readonly PositionItem? _item;

    public PositionEditWindow(PositionItem? item)
    {
        InitializeComponent();
        _item = item;
        InputMasks.Attach(SalaryBox, MaskKind.Digits);
        if (item != null)
        {
            HeaderText.Text = "Изменение должности";
            TitleBox.Text = item.Title;
            SalaryBox.Text = ((long)item.Salary).ToString();
            RequirementsBox.Text = item.Requirements ?? "";
        }
        else
        {
            HeaderText.Text = "Новая должность";
        }
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        if (string.IsNullOrWhiteSpace(TitleBox.Text))
            { ErrorText.Text = "Укажите название должности."; return; }
        if (!decimal.TryParse(SalaryBox.Text, out var salary) || salary <= 0)
            { ErrorText.Text = "Оклад должен быть числом больше нуля."; return; }

        var dto = new
        {
            title = TitleBox.Text.Trim(),
            salary,
            requirements = RequirementsBox.Text.Trim()
        };
        SaveButton.IsEnabled = false;
        var result = _item == null
            ? await Api.CreatePositionAsync(dto)
            : await Api.UpdatePositionAsync(_item.PositionId, dto);
        SaveButton.IsEnabled = true;

        if (!result.Ok) { ErrorText.Text = result.Error; return; }
        DialogResult = true;
    }
}
