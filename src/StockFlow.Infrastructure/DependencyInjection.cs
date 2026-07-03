using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StockFlow.Application.Interfaces;
using StockFlow.Core.Interfaces;
using StockFlow.Infrastructure.Data;
using StockFlow.Infrastructure.Repositories;
using StockFlow.Infrastructure.Services;

namespace StockFlow.Infrastructure;

/// <summary>Infrastructure katmanının servislerini DI konteynerine kaydeder.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // Masaüstü uygulamada her ekran kendi taze DbContext'iyle çalışsın diye Transient.
        services.AddDbContext<StockFlowDbContext>(options =>
            options.UseSqlServer(connectionString), ServiceLifetime.Transient);

        // Oturum uygulama boyunca tekil olmalı
        services.AddSingleton<ISessionService, SessionService>();

        services.AddTransient<IUnitOfWork, UnitOfWork>();
        services.AddTransient<IAuditService, AuditService>();
        services.AddTransient<IAuthService, AuthService>();
        services.AddTransient<IProductService, ProductService>();
        services.AddTransient<IStockService, StockService>();
        services.AddTransient<IReportService, ReportService>();

        return services;
    }
}
