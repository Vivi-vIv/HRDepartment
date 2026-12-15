using System.Windows;
using HRDepartment.Common;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class HireWindow : Window
{
    public HireWindow()
    {
        InitializeComponent();
        InputMasks.Attach(FullNameBox, MaskKind.FullName);
        InputMasks.Attach(PassportBox, MaskKind.Passport);
        InputMasks.Attach(PhoneBox, MaskKind.Phone);
        EducationBox.ItemsSource = InputValidator.Educations;
        BirthPicker.DisplayDateEnd = DateTime.Today.AddYears(-18);
        HirePicker.SelectedDate = DateTime.Today;
        Loaded += async (_, _) =>
        {
            var result = await Api.GetPositionsAsync();
            if (result.Ok) PositionBox.ItemsSource = result.Data;
            else ErrorText.Text = result.Error;
        };
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        if (!InputValidator.IsValidFullName(FullNameBox.Text))
            { ErrorText.Text = "Введите ФИО полностью (не менее двух слов, только буквы, пробелы и дефисы)."; return; }
        if (BirthPicker.SelectedDate == null || !InputValidator.IsAdult(BirthPicker.SelectedDate.Value))
            { ErrorText.Text = "Укажите дату рождения: сотруднику должно быть не менее 18 лет."; return; }
        if (!InputValidator.IsValidPassport(PassportBox.Text))
            { ErrorText.Text = "Паспорт должен состоять из 10 цифр."; return; }
        if (string.IsNullOrWhiteSpace(AddressBox.Text))
            { ErrorText.Text = "Укажите адрес."; return; }
        if (!InputValidator.IsValidPhone(PhoneBox.Text))
            { ErrorText.Text = "Телефон должен состоять из кода +7 и 10 цифр."; return; }
        if (EducationBox.SelectedItem is not string education)
            { ErrorText.Text = "Выберите образование."; return; }
        if (PositionBox.SelectedValue is not int positionId)
            { ErrorText.Text = "Выберите должность."; return; }
        if (HirePicker.SelectedDate == null)
            { ErrorText.Text = "Укажите дату приёма."; return; }

        SaveButton.IsEnabled = false;
        var result = await Api.HireAsync(new
        {
            fullName = FullNameBox.Text.Trim(),
            birthDate = BirthPicker.SelectedDate.Value,
            passportNumber = InputValidator.NormalizePassport(PassportBox.Text),
            address = AddressBox.Text.Trim(),
            phone = InputValidator.NormalizePhone(PhoneBox.Text),
            education,
            positionId,
            hireDate = HirePicker.SelectedDate.Value
        });
        SaveButton.IsEnabled = true;

        if (!result.Ok)
        {
            ErrorText.Text = result.Error;
            return;
        }
        MessageBox.Show("Сотрудник принят на работу.", "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Information);
        DialogResult = true;
    }
}
