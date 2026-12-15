using System.Windows;
using System.Windows.Controls;
using HRDepartment.Wpf.Models;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class MainWindow : Window
{
    private bool _ready;
    private int _version;

    public MainWindow()
    {
        InitializeComponent();
        UserInfo.Text = $"{Session.Login} · {Session.Role}";
        BtnHire.Visibility = BtnTransfer.Visibility = BtnDismiss.Visibility =
            Session.IsHr ? Visibility.Visible : Visibility.Collapsed;
        BtnPositions.Visibility = BtnUsers.Visibility =
            Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        Loaded += async (_, _) =>
        {
            await LoadPositionsAsync();
            _ready = true;
            await LoadAsync();
        };
    }

    private async Task LoadPositionsAsync()
    {
        var result = await Api.GetPositionsAsync();
        var items = new List<PositionItem> { new() { PositionId = 0, Title = "Все должности" } };
        if (result.Ok && result.Data != null) items.AddRange(result.Data);
        PositionFilter.ItemsSource = items;
        PositionFilter.SelectedIndex = 0;
    }

    private async Task LoadAsync()
    {
        var version = ++_version;
        int? positionId = PositionFilter.SelectedValue is int pid && pid > 0 ? pid : null;
        bool? active = StatusFilter.SelectedIndex switch { 1 => true, 2 => false, _ => null };

        var result = await Api.GetEmployeesAsync(SearchBox.Text.Trim(), positionId, active);
        if (version != _version) return;

        if (!result.Ok || result.Data == null)
        {
            EmployeesGrid.ItemsSource = null;
            CountText.Text = result.Error;
            return;
        }
        EmployeesGrid.ItemsSource = result.Data;
        CountText.Text = $"Найдено сотрудников: {result.Data.Count}";
    }

    private EmployeeItem? Selected()
    {
        if (EmployeesGrid.SelectedItem is EmployeeItem item) return item;
        MessageBox.Show("Выберите сотрудника в таблице.", "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Information);
        return null;
    }

    private async void Filter_Changed(object sender, TextChangedEventArgs e)
    {
        if (_ready) await LoadAsync();
    }

    private async void Filter_Selected(object sender, SelectionChangedEventArgs e)
    {
        if (_ready) await LoadAsync();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        PositionFilter.SelectedIndex = 0;
        StatusFilter.SelectedIndex = 0;
    }

    private async void Hire_Click(object sender, RoutedEventArgs e)
    {
        var window = new HireWindow { Owner = this };
        if (window.ShowDialog() == true) await LoadAsync();
    }

    private async void Transfer_Click(object sender, RoutedEventArgs e)
    {
        var employee = Selected();
        if (employee == null) return;
        if (!employee.IsActive)
        {
            MessageBox.Show("Сотрудник уволен, перевод невозможен.", "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var window = new TransferWindow(employee) { Owner = this };
        if (window.ShowDialog() == true) await LoadAsync();
    }

    private async void Dismiss_Click(object sender, RoutedEventArgs e)
    {
        var employee = Selected();
        if (employee == null) return;
        if (!employee.IsActive)
        {
            MessageBox.Show("Сотрудник уже уволен.", "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var window = new DismissWindow(employee) { Owner = this };
        if (window.ShowDialog() == true) await LoadAsync();
    }

    private async void Card_Click(object sender, RoutedEventArgs e)
    {
        var employee = Selected();
        if (employee == null) return;
        new EmployeeCardWindow(employee.EmployeeId) { Owner = this }.ShowDialog();
        await LoadAsync();
    }

    private async void Grid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (EmployeesGrid.SelectedItem is EmployeeItem employee)
        {
            new EmployeeCardWindow(employee.EmployeeId) { Owner = this }.ShowDialog();
            await LoadAsync();
        }
    }

    private void Vacations_Click(object sender, RoutedEventArgs e)
        => new VacationsWindow { Owner = this }.ShowDialog();

    private void Report_Click(object sender, RoutedEventArgs e)
        => new ReportWindow { Owner = this }.ShowDialog();

    private async void Positions_Click(object sender, RoutedEventArgs e)
    {
        new PositionsWindow { Owner = this }.ShowDialog();
        await LoadPositionsAsync();
        await LoadAsync();
    }

    private void Users_Click(object sender, RoutedEventArgs e)
        => new UsersWindow { Owner = this }.ShowDialog();

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        Session.Clear();
        var login = new LoginWindow();
        Application.Current.MainWindow = login;
        login.Show();
        Close();
    }
}
