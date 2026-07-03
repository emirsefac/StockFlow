using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockFlow.Infrastructure;
using StockFlow.Infrastructure.Data;
using StockFlow.Desktop.ViewModels;
using StockFlow.Desktop.Views;

namespace StockFlow.Desktop;

public partial class App : System.Windows.Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Güvenlik ağı: yakalanmamış hatalar uygulamayı kapatmasın, kullanıcıya gösterilsin.
        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show(
                "Beklenmeyen bir hata oluştu:\n\n" + args.Exception.Message,
                "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var connectionString = config.GetConnectionString("DefaultConnection")!;

        var services = new ServiceCollection();
        services.AddInfrastructure(connectionString);

        // ViewModel'ler
        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<ProductsViewModel>();
        services.AddTransient<StockMovementsViewModel>();
        services.AddTransient<ReportsViewModel>();
        services.AddTransient<AuditViewModel>();

        // Pencereler
        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();

        Services = services.BuildServiceProvider();

        // Veritabanını oluştur + demo veriyi ekle
        try
        {
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<StockFlowDbContext>();
            await DbSeeder.SeedAsync(db);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Veritabanına bağlanılamadı. Lütfen SQL Server (LocalDB) kurulu olduğundan ve " +
                "appsettings.json içindeki bağlantı dizesinin doğru olduğundan emin olun.\n\n" +
                ex.Message,
                "Veritabanı Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
            return;
        }

        var login = Services.GetRequiredService<LoginWindow>();
        login.Show();
    }
}
