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

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        // PasswordBox.Password bir dependency property olmadığı için XAML'de bağlanamaz;
        // şifreyi burada, tıklama anında doğrudan okuyup komuta veriyoruz.
        var password = PasswordBox.Password;
        if (_vm.LoginCommand.CanExecute(password))
            _vm.LoginCommand.Execute(password);
    }

    private void OnLoginSucceeded()
    {
        var main = App.Services.GetRequiredService<MainWindow>();
        main.Show();
        _vm.LoginSucceeded -= OnLoginSucceeded;
        Close();
    }
}
