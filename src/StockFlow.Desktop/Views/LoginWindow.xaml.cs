using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using StockFlow.Desktop.ViewModels;

namespace StockFlow.Desktop.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _vm;

    public LoginWindow(LoginViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
        _vm.LoginSucceeded += OnLoginSucceeded;
    }

    private void OnLoginSucceeded()
    {
        var main = App.Services.GetRequiredService<MainWindow>();
        main.Show();
        _vm.LoginSucceeded -= OnLoginSucceeded;
        Close();
    }
}
