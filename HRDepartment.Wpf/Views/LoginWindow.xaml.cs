using System.Windows;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        InputMasks.Attach(LoginBox, MaskKind.Login);
        Loaded += (_, _) => LoginBox.Focus();
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        if (string.IsNullOrWhiteSpace(LoginBox.Text) || string.IsNullOrEmpty(PasswordBox.Password))
        {
            ErrorText.Text = "Введите логин и пароль.";
            return;
        }
        LoginButton.IsEnabled = false;
        var result = await Api.LoginAsync(LoginBox.Text.Trim(), PasswordBox.Password);
        LoginButton.IsEnabled = true;
        if (!result.Ok || result.Data == null)
        {
            ErrorText.Text = result.Error;
            return;
        }
        Session.Token = result.Data.Token;
        Session.Login = result.Data.Login;
        Session.Role = result.Data.Role;
        var main = new MainWindow();
        Application.Current.MainWindow = main;
        main.Show();
        Close();
    }
}
