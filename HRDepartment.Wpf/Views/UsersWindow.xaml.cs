using System.Windows;
using HRDepartment.Wpf.Models;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class UsersWindow : Window
{
    public UsersWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var result = await Api.GetUsersAsync();
        if (!result.Ok) { ErrorText.Text = result.Error; return; }
        ErrorText.Text = "";
        UsersGrid.ItemsSource = result.Data;
    }

    private UserItem? Selected()
    {
        if (UsersGrid.SelectedItem is UserItem item) return item;
        ErrorText.Text = "Выберите пользователя в таблице.";
        return null;
    }

    private async void Add_Click(object sender, RoutedEventArgs e)
    {
        if (new UserEditWindow(null) { Owner = this }.ShowDialog() == true) await LoadAsync();
    }

    private async void Edit_Click(object sender, RoutedEventArgs e)
    {
        var item = Selected();
        if (item == null) return;
        if (new UserEditWindow(item) { Owner = this }.ShowDialog() == true) await LoadAsync();
    }

    private void Grid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        => Edit_Click(sender, e);

    private async void Disable_Click(object sender, RoutedEventArgs e)
    {
        var item = Selected();
        if (item == null) return;
        if (!item.IsActive) { ErrorText.Text = "Учётная запись уже отключена."; return; }
        var answer = MessageBox.Show($"Отключить пользователя {item.Login}?", "Подтверждение",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        var result = await Api.UpdateUserAsync(item.UserId, new { roleId = item.RoleId, isActive = false });
        if (!result.Ok) { ErrorText.Text = result.Error; return; }
        await LoadAsync();
    }
}
