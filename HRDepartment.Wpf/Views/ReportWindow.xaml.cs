using System.Windows;
using ClosedXML.Excel;
using HRDepartment.Wpf.Models;
using HRDepartment.Wpf.Services;
using Microsoft.Win32;

namespace HRDepartment.Wpf.Views;

public partial class ReportWindow : Window
{
    private ReportResult? _report;

    public ReportWindow()
    {
        InitializeComponent();
        ToPicker.SelectedDate = DateTime.Today;
        FromPicker.SelectedDate = new DateTime(DateTime.Today.Year, 1, 1);
    }

    private async void Build_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        if (FromPicker.SelectedDate == null || ToPicker.SelectedDate == null)
            { ErrorText.Text = "Укажите даты начала и окончания периода."; return; }
        if (FromPicker.SelectedDate > ToPicker.SelectedDate)
            { ErrorText.Text = "Дата начала периода не может быть позже даты окончания."; return; }

        var result = await Api.GetReportAsync(FromPicker.SelectedDate.Value, ToPicker.SelectedDate.Value);
        if (!result.Ok || result.Data == null)
        {
            ErrorText.Text = result.Error;
            return;
        }
        _report = result.Data;
        ReportGrid.ItemsSource = _report.Items;
        var t = _report.Totals;
        TotalsText.Text = $"Всего событий: {t.Total}. Принято: {t.Hired}. Переведено: {t.Transferred}. Уволено: {t.Dismissed}.";
        ExportButton.IsEnabled = true;
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        if (_report == null) return;
        var dialog = new SaveFileDialog
        {
            Filter = "Книга Excel (*.xlsx)|*.xlsx",
            FileName = $"Движение_кадров_{_report.From:yyyyMMdd}_{_report.To:yyyyMMdd}.xlsx"
        };
        if (dialog.ShowDialog(this) != true) return;

        try
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Движение кадров");
            sheet.Cell(1, 1).Value = $"Отчёт о движении кадров за период {_report.From:dd.MM.yyyy} – {_report.To:dd.MM.yyyy}";
            sheet.Range(1, 1, 1, 5).Merge().Style.Font.SetBold();

            var headers = new[] { "Дата", "Сотрудник", "Должность", "Событие", "Основание" };
            for (var i = 0; i < headers.Length; i++)
            {
                var cell = sheet.Cell(3, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.SetBold();
                cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#1E3A8A"));
                cell.Style.Font.SetFontColor(XLColor.White);
            }

            var row = 4;
            foreach (var item in _report.Items)
            {
                sheet.Cell(row, 1).Value = item.MovementDate.ToString("dd.MM.yyyy");
                sheet.Cell(row, 2).Value = item.EmployeeName;
                sheet.Cell(row, 3).Value = item.PositionTitle;
                sheet.Cell(row, 4).Value = item.MovementType;
                sheet.Cell(row, 5).Value = item.Reason;
                row++;
            }

            row++;
            var totals = _report.Totals;
            sheet.Cell(row, 1).Value = $"Всего событий: {totals.Total}. Принято: {totals.Hired}. Переведено: {totals.Transferred}. Уволено: {totals.Dismissed}.";
            sheet.Cell(row, 1).Style.Font.SetBold();

            sheet.Columns().AdjustToContents();
            workbook.SaveAs(dialog.FileName);
            MessageBox.Show("Отчёт сохранён.", "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить файл: " + ex.Message, "Отдел кадров", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
