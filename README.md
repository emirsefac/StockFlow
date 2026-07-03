# 📦 StockFlow — Stok & Depo Yönetim Sistemi

**StockFlow**, işletmelerin ürün, stok ve depo süreçlerini yönetmesi için geliştirilmiş,
**katmanlı (clean) mimari** ile tasarlanmış kurumsal bir **masaüstü uygulamasıdır**.
Rol tabanlı yetkilendirme, stok hareket geçmişi, kritik stok uyarıları ve denetim (audit)
kaydı gibi kurumsal yazılımların olmazsa olmaz özelliklerini içerir.

> .NET 8 • WPF (MVVM) • Entity Framework Core • SQL Server

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![WPF](https://img.shields.io/badge/UI-WPF%20(MVVM)-2563EB)
![EF Core](https://img.shields.io/badge/ORM-EF%20Core%208-16A34A)
![SQL Server](https://img.shields.io/badge/DB-SQL%20Server-CC2927)
![License](https://img.shields.io/badge/license-MIT-black)

---

## ✨ Özellikler

| Modül | Açıklama |
|-------|----------|
| 🔐 **Kimlik Doğrulama** | Kullanıcı adı + şifre ile giriş. Şifreler **BCrypt** ile hash'lenerek saklanır. |
| 👥 **Rol Tabanlı Yetki** | Yönetici / Depo Sorumlusu / Görüntüleyici rolleri; her rol farklı yetkilere sahiptir. |
| 📦 **Ürün Yönetimi** | Ürün ekleme, düzenleme, silme (soft-delete); kategori & tedarikçi ilişkileri. |
| 🔄 **Stok Hareketleri** | Giriş / çıkış / sayım düzeltmesi; her hareket izlenebilir şekilde loglanır. |
| ⚠️ **Kritik Stok Uyarısı** | Kritik seviyenin altına düşen ürünler panoda ve listede işaretlenir. |
| 📊 **Raporlama** | Stok değeri raporu ve **CSV dışa aktarma**. |
| 🛡️ **Denetim Kaydı (Audit Log)** | "Kim, ne zaman, ne yaptı" bilgisi; yalnızca yöneticiye görünür. |
| 📈 **Gösterge Paneli** | Toplam ürün, kategori, kritik stok, stok değeri ve günlük hareket özeti. |

---

## 🧱 Mimari

Proje, sorumlulukların ayrıştığı **4 katmanlı temiz mimari** ile tasarlanmıştır:

```
┌─────────────────────────────────────────────┐
│  StockFlow.Desktop  (WPF · MVVM · DI)         │  ← Sunum katmanı
│  Views, ViewModels, Converters                │
└───────────────┬─────────────────────────────┘
                │ arayüzler üzerinden
┌───────────────▼─────────────────────────────┐
│  StockFlow.Application                        │  ← Uygulama katmanı
│  Servis arayüzleri, DTO'lar, Result tipleri   │
└───────────────┬─────────────────────────────┘
                │
┌───────────────▼─────────────────────────────┐
│  StockFlow.Infrastructure                     │  ← Altyapı katmanı
│  EF Core DbContext, Repository, UnitOfWork,   │
│  Servis implementasyonları, Migrations, Seed  │
└───────────────┬─────────────────────────────┘
                │
┌───────────────▼─────────────────────────────┐
│  StockFlow.Core                               │  ← Çekirdek (bağımlılıksız)
│  Entity'ler, Enum'lar, Repository arayüzleri  │
└─────────────────────────────────────────────┘
```

**Uygulanan yaklaşımlar:** Dependency Injection, Repository + Unit of Work,
DTO kullanımı, soft-delete, global query filter, MVVM (komut & binding),
async/await ile asenkron veri erişimi.

---

## 🗄️ Veritabanı Şeması (özet)

- **Users** — personel & roller (BCrypt şifre)
- **Categories** — ürün kategorileri
- **Suppliers** — tedarikçiler
- **Products** — ürünler (stok miktarı, kritik seviye, fiyat)
- **StockMovements** — stok giriş/çıkış geçmişi (kullanıcı ve ürün ilişkili)
- **AuditLogs** — denetim kayıtları

İlişkiler: `Category 1—N Product`, `Supplier 1—N Product`,
`Product 1—N StockMovement`, `User 1—N StockMovement`.

---

## 🚀 Kurulum & Çalıştırma

### Gereksinimler
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- **SQL Server** veya **SQL Server LocalDB** (Visual Studio ile birlikte gelir)
- Windows (WPF uygulaması)

### Adımlar

```bash
# 1) Depoyu klonlayın
git clone https://github.com/emirsefac/StockFlow.git
cd StockFlow

# 2) Bağımlılıkları yükleyin
dotnet restore

# 3) (Gerekliyse) bağlantı dizesini düzenleyin
#    src/StockFlow.Desktop/appsettings.json

# 4) Uygulamayı çalıştırın
dotnet run --project src/StockFlow.Desktop
```

> Uygulama ilk açılışta veritabanını **otomatik oluşturur** (migration uygular)
> ve **demo veriyi** (kullanıcılar, kategoriler, örnek ürünler) ekler.
> Ayrıca migration'ı elle uygulamak isterseniz:
> `dotnet ef database update --project src/StockFlow.Infrastructure`

### Demo Hesapları

| Kullanıcı Adı | Şifre | Rol | Yetki |
|---------------|-------|-----|-------|
| `admin` | `Admin123!` | Yönetici | Tüm işlemler + denetim kaydı |
| `depo` | `Depo123!` | Depo Sorumlusu | Ürün & stok yönetimi |
| `izleyici` | `Izle123!` | Görüntüleyici | Sadece görüntüleme & rapor |

---

## 🗂️ Proje Yapısı

```
StockFlow/
├── src/
│   ├── StockFlow.Core/           # Entity, Enum, Interface (bağımlılıksız çekirdek)
│   ├── StockFlow.Application/    # Servis arayüzleri, DTO, Result
│   ├── StockFlow.Infrastructure/ # EF Core, Repository, UnitOfWork, Servisler, Seed
│   └── StockFlow.Desktop/        # WPF UI (Views, ViewModels, MVVM altyapısı)
└── StockFlow.sln
```

---

## 🛠️ Kullanılan Teknolojiler

- **Dil:** C# 12 (.NET 8)
- **Arayüz:** WPF, MVVM deseni
- **ORM:** Entity Framework Core 8 (Code-First + Migrations)
- **Veritabanı:** SQL Server / LocalDB
- **Güvenlik:** BCrypt.Net (şifre hash'leme)
- **Bağımlılık Enjeksiyonu:** Microsoft.Extensions.DependencyInjection
- **Yapılandırma:** Microsoft.Extensions.Configuration (appsettings.json)

---

## 🤖 Geliştirme Notu

Bu proje geliştirilirken, kod kalitesini ve geliştirme verimliliğini artırmak amacıyla
**yapay zeka destekli geliştirme (AI-assisted development)** araçlarından yararlanılmıştır.
Mimari kararlar, tasarım ve gözden geçirme süreçleri geliştirici tarafından yönetilmiştir.

---

## 📄 Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır.

---

## 👤 Geliştirici

**Emir Sefa Cerit** — .NET Web Developer
🔗 GitHub: [@emirsefac](https://github.com/emirsefac)
