using Microsoft.EntityFrameworkCore;
using StockFlow.Core.Entities;
using StockFlow.Core.Enums;

namespace StockFlow.Infrastructure.Data;

/// <summary>
/// Veritabanını oluşturur (migration uygular) ve ilk kez çalışıyorsa
/// örnek admin kullanıcısı ve demo veriyi ekler.
/// </summary>
public static class DbSeeder
{
    public const string DefaultAdminUser = "admin";
    public const string DefaultAdminPassword = "Admin123!";

    public static async Task SeedAsync(StockFlowDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new User
                {
                    FullName = "Sistem Yöneticisi",
                    Username = DefaultAdminUser,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(DefaultAdminPassword),
                    Role = UserRole.Admin
                },
                new User
                {
                    FullName = "Depo Sorumlusu",
                    Username = "depo",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Depo123!"),
                    Role = UserRole.WarehouseManager
                },
                new User
                {
                    FullName = "Rapor Kullanıcısı",
                    Username = "izleyici",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Izle123!"),
                    Role = UserRole.Viewer
                });
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            var electronics = new Category { Name = "Elektronik", Description = "Elektronik ürünler" };
            var stationery = new Category { Name = "Kırtasiye", Description = "Ofis ve kırtasiye" };
            var food = new Category { Name = "Gıda", Description = "Gıda ürünleri" };
            db.Categories.AddRange(electronics, stationery, food);

            var supplier = new Supplier
            {
                Name = "Örnek Tedarik A.Ş.",
                ContactPerson = "Ahmet Yılmaz",
                Phone = "0212 000 0000",
                Email = "info@ornektedarik.com"
            };
            db.Suppliers.Add(supplier);
            await db.SaveChangesAsync();

            db.Products.AddRange(
                new Product { SKU = "ELK-001", Name = "Kablosuz Mouse", Unit = "Adet", PurchasePrice = 120, SalePrice = 199, Quantity = 45, CriticalLevel = 10, CategoryId = electronics.Id, SupplierId = supplier.Id },
                new Product { SKU = "ELK-002", Name = "Mekanik Klavye", Unit = "Adet", PurchasePrice = 450, SalePrice = 699, Quantity = 8, CriticalLevel = 10, CategoryId = electronics.Id, SupplierId = supplier.Id },
                new Product { SKU = "KRT-001", Name = "A4 Fotokopi Kağıdı", Unit = "Paket", PurchasePrice = 85, SalePrice = 130, Quantity = 200, CriticalLevel = 50, CategoryId = stationery.Id, SupplierId = supplier.Id },
                new Product { SKU = "KRT-002", Name = "Tükenmez Kalem (50'li)", Unit = "Kutu", PurchasePrice = 60, SalePrice = 95, Quantity = 5, CriticalLevel = 15, CategoryId = stationery.Id, SupplierId = supplier.Id },
                new Product { SKU = "GDA-001", Name = "Filtre Kahve 1kg", Unit = "Adet", PurchasePrice = 210, SalePrice = 320, Quantity = 30, CriticalLevel = 8, CategoryId = food.Id, SupplierId = supplier.Id });
            await db.SaveChangesAsync();
        }
    }
}
