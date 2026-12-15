using System.Windows;
using HRDepartment.Wpf.Models;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class TransferWindow : Window
{
    private readonly EmployeeItem _employee;

    public TransferWindow(EmployeeItem employee)
    {
        InitializeComponent();
        _employee = employee;
        EmployeeText.Text = $"{employee.FullName}. Текущая должность: {employee.PositionTitle}";
        DatePick.SelectedDate = DateTime.Today;
        Loaded += async (_, _) =>
        {
            var result = await Api.GetPositionsAsync();
            if (result.Ok && result.Data != null)
                PositionBox.ItemsSource = result.Data.Where(p => p.PositionId != _employee.PositionId).ToList();
            else
                ErrorText.Text = result.Error;
        };
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        if (PositionBox.SelectedValue is not int positionId)
            { ErrorText.Text = "Выберите новую должность."; return; }
        if (DatePick.SelectedDate == null)
            { ErrorText.Text = "Укажите дату перевода."; return; }

        SaveButton.IsEnabled = false;
        var result = await Api.TransferAsync(_employee.EmployeeId, new
        {
            positionId,
            reason = ReasonBox.Text.Trim(),
            transferDate = DatePick.SelectedDate.Value
        });
        SaveButton.IsEnabled = true;

        if (!result.Ok) { ErrorText.Text = result.Error; return; }
        DialogResult = true;
    }
}
