using System.Windows.Input;
using StockFlow.Application.Interfaces;
using StockFlow.Desktop.Mvvm;

namespace StockFlow.Desktop.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _auth;

    public LoginViewModel(IAuthService auth)
    {
        _auth = auth;
        LoginCommand = new AsyncRelayCommand(async p => await LoginAsync(p as string));
    }

    private string _username = "admin";
    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    private string? _error;
    public string? Error
    {
        get => _error;
        set { SetProperty(ref _error, value); OnPropertyChanged(nameof(HasError)); }
    }

    public bool HasError => !string.IsNullOrEmpty(Error);

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public ICommand LoginCommand { get; }

    /// <summary>Giriş başarılı olduğunda tetiklenir (pencere geçişi için).</summary>
    public event Action? LoginSucceeded;

    private async Task LoginAsync(string? password)
    {
        Error = null;
        IsBusy = true;
        try
        {
            var result = await _auth.LoginAsync(Username?.Trim() ?? "", password ?? "");
            if (result.Success)
                LoginSucceeded?.Invoke();
            else
                Error = result.Error;
        }
        catch (Exception ex)
        {
            Error = "Beklenmeyen hata: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
