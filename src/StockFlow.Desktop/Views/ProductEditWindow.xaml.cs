using System.Windows;
using StockFlow.Desktop.ViewModels;

namespace StockFlow.Desktop.Views;

public partial class ProductEditWindow : Window
{
    public ProductEditWindow() => InitializeComponent();

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not ProductEditViewModel vm) return;

        var error = vm.Validate();
        if (error is not null)
        {
            MessageBox.Show(error, "Eksik/Hatalı Bilgi", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
    }
}
