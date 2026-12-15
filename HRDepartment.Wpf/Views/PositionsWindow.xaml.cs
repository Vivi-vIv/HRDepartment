using System.Windows;
using HRDepartment.Wpf.Models;
using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Views;

public partial class PositionsWindow : Window
{
    public PositionsWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var result = await Api.GetPositionsAsync();
        if (!result.Ok)
        {
            MessageBox.Show(result.Error, "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        PositionsGrid.ItemsSource = result.Data;
    }

    private PositionItem? Selected()
    {
        if (PositionsGrid.SelectedItem is PositionItem item) return item;
        MessageBox.Show("Выберите должность в таблице.", "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Information);
        return null;
    }

    private async void Add_Click(object sender, RoutedEventArgs e)
    {
        if (new PositionEditWindow(null) { Owner = this }.ShowDialog() == true) await LoadAsync();
    }

    private async void Edit_Click(object sender, RoutedEventArgs e)
    {
        var item = Selected();
        if (item == null) return;
        if (new PositionEditWindow(item) { Owner = this }.ShowDialog() == true) await LoadAsync();
    }

    private void Grid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        => Edit_Click(sender, e);

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        var item = Selected();
        if (item == null) return;
        var answer = MessageBox.Show($"Удалить должность «{item.Title}»?", "Подтверждение",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        var result = await Api.DeletePositionAsync(item.PositionId);
        if (!result.Ok)
        {
            MessageBox.Show(result.Error, "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        await LoadAsync();
    }
}
