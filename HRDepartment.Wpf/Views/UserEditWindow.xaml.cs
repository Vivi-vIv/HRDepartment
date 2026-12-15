using System.Windows;
using HRDepartment.Common;
using HRDepartment.Wpf.Models;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class UserEditWindow : Window
{
    private readonly UserItem? _user;

    public UserEditWindow(UserItem? user)
    {
        InitializeComponent();
        _user = user;
        InputMasks.Attach(LoginBox, MaskKind.Login);
        RoleBox.ItemsSource = RoleItem.All;
        if (user == null)
        {
            HeaderText.Text = "Новый пользователь";
            RoleBox.SelectedValue = 2;
        }
        else
        {
            HeaderText.Text = "Изменение пользователя";
            LoginBox.Text = user.Login;
            LoginBox.IsEnabled = false;
            PasswordLabel.Text = "Новый пароль (оставьте пустым, чтобы не менять)";
            RoleBox.SelectedValue = user.RoleId;
            ActiveBox.IsChecked = user.IsActive;
        }
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        if (RoleBox.SelectedValue is not int roleId)
            { ErrorText.Text = "Выберите роль."; return; }

        if (_user == null)
        {
            if (!InputValidator.IsValidLogin(LoginBox.Text))
                { ErrorText.Text = "Логин: не менее 3 символов, латиница, цифры и знаки «_», «.», «-»."; return; }
            if (!InputValidator.IsValidPassword(PasswordBox.Password))
                { ErrorText.Text = "Пароль должен содержать не менее 6 символов."; return; }
        }
        else if (PasswordBox.Password.Length > 0 && !InputValidator.IsValidPassword(PasswordBox.Password))
        {
            ErrorText.Text = "Пароль должен содержать не менее 6 символов.";
            return;
        }

        SaveButton.IsEnabled = false;
        var result = _user == null
            ? await Api.CreateUserAsync(new { login = LoginBox.Text, password = PasswordBox.Password, roleId })
            : await Api.UpdateUserAsync(_user.UserId, new
            {
                password = PasswordBox.Password.Length > 0 ? PasswordBox.Password : null,
                roleId,
                isActive = ActiveBox.IsChecked == true
            });
        SaveButton.IsEnabled = true;

        if (!result.Ok) { ErrorText.Text = result.Error; return; }
        DialogResult = true;
    }
}
