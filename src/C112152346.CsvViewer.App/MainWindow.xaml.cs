using System.IO;
using System.Windows;
using C112152346.CsvViewer.App.ViewModels;

namespace C112152346.CsvViewer.App;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var csvPath = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "臺北市抽籤人數統計表.csv");
        DataContext = new MainViewModel(csvPath);
    }
}