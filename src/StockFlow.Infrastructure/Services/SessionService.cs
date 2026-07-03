using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Core.Enums;

namespace StockFlow.Infrastructure.Services;

/// <summary>Giriş yapmış kullanıcının oturumunu tutan servis (uygulama boyunca tekil).</summary>
public class SessionService : ISessionService
{
    public CurrentUser? Current { get; private set; }

    public void SetCurrent(CurrentUser user) => Current = user;

    public void Clear() => Current = null;

    public bool IsInRole(params UserRole[] roles)
        => Current is not null && roles.Contains(Current.Role);
}
