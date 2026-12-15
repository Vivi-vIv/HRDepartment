using System.Windows;
using System.Windows.Controls;
using HRDepartment.Wpf.Models;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class VacationsWindow : Window
{
    private bool _ready;

    public VacationsWindow()
    {
        InitializeComponent();
        AddPanel.Visibility = Session.IsHr ? Visibility.Visible : Visibility.Collapsed;
        Loaded += async (_, _) => await InitAsync();
    }

    private async Task InitAsync()
    {
        var employees = await Api.GetEmployeesAsync(null, null, null);
        if (!employees.Ok || employees.Data == null)
        {
            MessageBox.Show(employees.Error, "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var filter = new List<EmployeeItem> { new() { EmployeeId = 0, FullName = "Все сотрудники" } };
        filter.AddRange(employees.Data);
        FilterBox.ItemsSource = filter;
        FilterBox.SelectedIndex = 0;
        EmployeeBox.ItemsSource = employees.Data.Where(x => x.IsActive).ToList();

        var types = await Api.GetVacationTypesAsync();
        if (types.Ok) TypeBox.ItemsSource = types.Data;

        _ready = true;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        int? employeeId = FilterBox.SelectedValue is int id && id > 0 ? id : null;
        var result = await Api.GetVacationsAsync(employeeId);
        if (!result.Ok)
        {
            ErrorText.Text = result.Error;
            return;
        }
        VacationsGrid.ItemsSource = result.Data;
    }

    private async void Filter_Selected(object sender, SelectionChangedEventArgs e)
    {
        if (_ready) await LoadAsync();
    }

    private async void Add_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        if (EmployeeBox.SelectedValue is not int employeeId)
            { ErrorText.Text = "Выберите сотрудника."; return; }
        if (TypeBox.SelectedValue is not int typeId)
            { ErrorText.Text = "Выберите тип отпуска."; return; }
        if (StartPicker.SelectedDate == null || EndPicker.SelectedDate == null)
            { ErrorText.Text = "Укажите даты начала и окончания отпуска."; return; }
        if (EndPicker.SelectedDate < StartPicker.SelectedDate)
            { ErrorText.Text = "Дата окончания не может быть раньше даты начала."; return; }

        AddButton.IsEnabled = false;
        var result = await Api.CreateVacationAsync(new
        {
            employeeId,
            vacationTypeId = typeId,
            startDate = StartPicker.SelectedDate.Value,
            endDate = EndPicker.SelectedDate.Value
        });
        AddButton.IsEnabled = true;

        if (!result.Ok) { ErrorText.Text = result.Error; return; }
        await LoadAsync();
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        if (VacationsGrid.SelectedItem is not VacationItem item)
            { ErrorText.Text = "Выберите запись об отпуске в таблице."; return; }
        var answer = MessageBox.Show($"Удалить отпуск сотрудника {item.EmployeeName} ({item.StartText} – {item.EndText})?",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        var result = await Api.DeleteVacationAsync(item.VacationId);
        if (!result.Ok) { ErrorText.Text = result.Error; return; }
        await LoadAsync();
    }
}
