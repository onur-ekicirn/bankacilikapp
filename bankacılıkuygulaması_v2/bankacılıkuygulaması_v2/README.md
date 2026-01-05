# Dijital Bankacılık Masaüstü Uygulaması

C# ve Windows Forms ile geliştirilmiş, bireysel kullanıcıların temel bankacılık işlemlerini yapabildiği çok katmanlı bir masaüstü uygulamasıdır.

## Özellikler

- ✅ Kullanıcı giriş sistemi (Login/Register)
- ✅ Hesap oluşturma ve yönetimi
- ✅ Para transferi (Stored Procedure ile güvenli)
- ✅ Bakiye görüntüleme
- ✅ İşlem geçmişi görüntüleme
- ✅ Güvenlik ve veri bütünlüğü kontrolleri

## Teknolojiler

- **.NET 8.0** - Windows Forms
- **Entity Framework Core 8.0** - ORM
- **ADO.NET** - Stored Procedure'ler için
- **MSSQL Server** - Veritabanı
- **Repository Pattern** - Veri erişim katmanı
- **Katmanlı Mimari** - Temiz kod prensipleri

## Proje Yapısı

```
bankacılıkuygulaması_v2/
├── Models/                 # Entity sınıfları
│   ├── User.cs
│   ├── Account.cs
│   └── Transaction.cs
├── Data/                   # Veri erişim katmanı
│   ├── BankingDbContext.cs
│   ├── AdoNetHelper.cs
│   └── Repository/
│       ├── IUserRepository.cs
│       ├── UserRepository.cs
│       ├── IAccountRepository.cs
│       ├── AccountRepository.cs
│       ├── ITransactionRepository.cs
│       └── TransactionRepository.cs
├── Business/               # İş mantığı katmanı
│   └── Services/
│       ├── IAuthenticationService.cs
│       ├── AuthenticationService.cs
│       ├── IAccountService.cs
│       ├── AccountService.cs
│       ├── ITransactionService.cs
│       └── TransactionService.cs
├── Forms/                  # Presentation katmanı
│   ├── LoginForm.cs
│   ├── RegisterForm.cs
│   ├── DashboardForm.cs
│   ├── CreateAccountForm.cs
│   ├── TransferForm.cs
│   └── TransactionHistoryForm.cs
├── Database/               # Veritabanı script'leri
│   ├── CreateDatabase.sql
│   └── StoredProcedures.sql
├── app.config              # Connection string yapılandırması
└── Program.cs              # Uygulama giriş noktası
```

## Kurulum

### 1. Veritabanı Kurulumu

1. SQL Server Management Studio (SSMS) veya Azure Data Studio'yu açın
2. `Database/CreateDatabase.sql` dosyasını çalıştırın
3. Bu script veritabanını, tabloları ve stored procedure'leri oluşturur

### 2. Connection String Yapılandırması

`app.config` dosyasındaki connection string'i kendi SQL Server ayarlarınıza göre düzenleyin:

```xml
<connectionStrings>
    <add name="BankingDbConnection" 
         connectionString="Server=localhost;Database=BankingDB;Integrated Security=true;TrustServerCertificate=true;" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 3. NuGet Paketlerini Yükleme

Projeyi Visual Studio'da açtığınızda NuGet paketleri otomatik olarak restore edilir. Manuel olarak restore etmek için:

```bash
dotnet restore
```

### 4. Uygulamayı Çalıştırma

Visual Studio'da projeyi çalıştırın veya:

```bash
dotnet run
```

## Kullanım

1. **Kayıt Ol**: İlk kullanımda yeni bir kullanıcı hesabı oluşturun
2. **Giriş Yap**: Oluşturduğunuz kullanıcı adı ve şifre ile giriş yapın
3. **Hesap Oluştur**: İlk girişte otomatik olarak bir hesap oluşturulur, isterseniz yeni hesaplar ekleyebilirsiniz
4. **Para Transferi**: Hesap seçerek para transferi yapabilirsiniz
5. **İşlem Geçmişi**: Tüm işlemlerinizi görüntüleyebilirsiniz

## Stored Procedures

Uygulamada kritik işlemler için stored procedure'ler kullanılmıştır:

- `sp_TransferMoney` - Para transferi işlemi (Transaction güvenliği ile)
- `sp_GetTransactionHistory` - Hesap işlem geçmişi
- `sp_GetUserTransactionHistory` - Kullanıcı işlem geçmişi

## Güvenlik Özellikleri

- Şifreler SHA256 ile hash'lenir
- Transaction yönetimi ile veri bütünlüğü korunur
- Stored Procedure'ler ile SQL Injection koruması
- Input validasyonları

## Katmanlı Mimari

Proje temiz kod prensipleri ve katmanlı mimari ile geliştirilmiştir:

1. **Models**: Veri modelleri
2. **Data**: Veri erişim katmanı (Entity Framework + ADO.NET)
3. **Business**: İş mantığı katmanı
4. **Forms**: Kullanıcı arayüzü katmanı

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

