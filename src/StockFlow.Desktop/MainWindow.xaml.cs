using System.Windows;
using StockFlow.Desktop.ViewModels;

namespace StockFlow.Desktop;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }
}
