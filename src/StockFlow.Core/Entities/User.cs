using StockFlow.Core.Enums;

namespace StockFlow.Core.Entities;

/// <summary>Sisteme giriş yapan personel. Şifre BCrypt ile hash'lenerek saklanır.</summary>
public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Viewer;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
}
