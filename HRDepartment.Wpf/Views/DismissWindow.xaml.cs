using System.Windows;
using HRDepartment.Wpf.Models;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class DismissWindow : Window
{
    private readonly EmployeeItem _employee;

    public DismissWindow(EmployeeItem employee)
    {
        InitializeComponent();
        _employee = employee;
        EmployeeText.Text = $"{employee.FullName}. Должность: {employee.PositionTitle}";
        DatePick.SelectedDate = DateTime.Today;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        if (string.IsNullOrWhiteSpace(ReasonBox.Text) || ReasonBox.Text.Trim().Length < 3)
            { ErrorText.Text = "Укажите причину увольнения."; return; }
        if (DatePick.SelectedDate == null)
            { ErrorText.Text = "Укажите дату увольнения."; return; }

        var answer = MessageBox.Show($"Уволить сотрудника {_employee.FullName}?", "Подтверждение",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        SaveButton.IsEnabled = false;
        var result = await Api.DismissAsync(_employee.EmployeeId, new
        {
            reason = ReasonBox.Text.Trim(),
            dismissDate = DatePick.SelectedDate.Value
        });
        SaveButton.IsEnabled = true;

        if (!result.Ok) { ErrorText.Text = result.Error; return; }
        DialogResult = true;
    }
}
