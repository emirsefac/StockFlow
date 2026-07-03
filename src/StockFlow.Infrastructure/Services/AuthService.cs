using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Common;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Services;

/// <summary>Kullanıcı adı + şifre ile kimlik doğrulama. Şifreler BCrypt ile doğrulanır.</summary>
public class AuthService : IAuthService
{
    private readonly StockFlowDbContext _db;
    private readonly ISessionService _session;
    private readonly IAuditService _audit;

    public AuthService(StockFlowDbContext db, ISessionService session, IAuditService audit)
    {
        _db = db;
        _session = session;
        _audit = audit;
    }

    public async Task<Result<CurrentUser>> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return Result<CurrentUser>.Fail("Kullanıcı adı ve şifre boş olamaz.");

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);

        if (user is null || !user.IsActive)
            return Result<CurrentUser>.Fail("Kullanıcı bulunamadı veya pasif.");

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return Result<CurrentUser>.Fail("Kullanıcı adı veya şifre hatalı.");

        user.LastLoginAt = DateTime.Now;
        await _db.SaveChangesAsync();

        var current = new CurrentUser(user.Id, user.FullName, user.Username, user.Role);
        _session.SetCurrent(current);
        await _audit.LogAsync("Giriş Yapıldı", "User", $"{user.Username} sisteme giriş yaptı.");

        return Result<CurrentUser>.Ok(current);
    }
}
