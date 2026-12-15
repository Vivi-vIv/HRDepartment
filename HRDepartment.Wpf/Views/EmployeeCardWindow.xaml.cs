using System.Windows;
using HRDepartment.Common;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class EmployeeCardWindow : Window
{
    private readonly int _id;

    public EmployeeCardWindow(int employeeId)
    {
        InitializeComponent();
        _id = employeeId;
        InputMasks.Attach(FullNameBox, MaskKind.FullName);
        InputMasks.Attach(PhoneBox, MaskKind.Phone);
        EducationBox.ItemsSource = InputValidator.Educations;

        var canEdit = Session.IsHr;
        FullNameBox.IsReadOnly = PhoneBox.IsReadOnly = AddressBox.IsReadOnly = !canEdit;
        EducationBox.IsEnabled = canEdit;
        SaveButton.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;

        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var result = await Api.GetEmployeeAsync(_id);
        if (!result.Ok || result.Data == null)
        {
            ErrorText.Text = result.Error;
            return;
        }
        var d = result.Data;
        FullNameBox.Text = d.FullName;
        PhoneBox.Text = d.Phone;
        AddressBox.Text = d.Address;
        EducationBox.SelectedItem = d.Education;
        PassportText.Text = InputMasks.FormatPassport(d.PassportNumber);
        BirthText.Text = d.BirthDate.ToString("dd.MM.yyyy");
        PositionText.Text = d.PositionTitle ?? "";
        StatusText.Text = d.IsActive ? "Работает" : "Уволен";
        StatusText.Foreground = d.IsActive
            ? (System.Windows.Media.Brush)FindResource("SuccessBrush")
            : (System.Windows.Media.Brush)FindResource("DangerBrush");
        MovementsGrid.ItemsSource = d.Movements;
        VacationsGrid.ItemsSource = d.Vacations;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        if (!InputValidator.IsValidFullName(FullNameBox.Text))
            { ErrorText.Text = "Введите ФИО полностью (только буквы, пробелы и дефисы)."; return; }
        if (!InputValidator.IsValidPhone(PhoneBox.Text))
            { ErrorText.Text = "Телефон должен состоять из кода +7 и 10 цифр."; return; }
        if (string.IsNullOrWhiteSpace(AddressBox.Text))
            { ErrorText.Text = "Укажите адрес."; return; }
        if (EducationBox.SelectedItem is not string education)
            { ErrorText.Text = "Выберите образование."; return; }

        SaveButton.IsEnabled = false;
        var result = await Api.UpdateEmployeeAsync(_id, new
        {
            fullName = FullNameBox.Text.Trim(),
            address = AddressBox.Text.Trim(),
            phone = InputValidator.NormalizePhone(PhoneBox.Text),
            education
        });
        SaveButton.IsEnabled = true;

        if (!result.Ok) { ErrorText.Text = result.Error; return; }
        MessageBox.Show("Данные сохранены.", "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
