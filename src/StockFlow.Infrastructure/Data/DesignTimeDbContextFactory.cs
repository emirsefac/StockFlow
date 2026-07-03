using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StockFlow.Infrastructure.Data;

/// <summary>
/// EF Core migration komutlarının (dotnet ef migrations add ...) tasarım zamanında
/// DbContext oluşturabilmesi için kullanılan factory.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<StockFlowDbContext>
{
    public StockFlowDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<StockFlowDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=StockFlowDb;Trusted_Connection=True;MultipleActiveResultSets=true")
            .Options;

        return new StockFlowDbContext(options);
    }
}
