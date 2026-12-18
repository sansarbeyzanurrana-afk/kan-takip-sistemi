# 🩸 Kan Takip Sistemi

Kan bağışçılarını (donörleri) ve kan ihtiyacı olan hastaları kaydetmek, listelemek, kan grubuna göre aramak ve kayıtları güncellemek/silmek için geliştirilmiş bir **C# Windows Forms** masaüstü uygulaması.

> Bingöl Üniversitesi · Bilişim Teknolojileri MYO · Bilgisayar Programcılığı

## Özellikler

| Ekran | Açıklama |
|---|---|
| **Giriş** | Kullanıcı adı / şifre ekranı, "şifreyi göster" seçeneği |
| **Donör Kayıt** | Ad, soyad, kan grubu, telefon ve şehir (81 il) ile yeni bağışçı ekleme |
| **Bağışçılar** | Bağışçı ekleme ve tüm bağışçıları tabloda listeleme |
| **Hastalar** | Ad, soyad, TC (11 hane kontrolü), telefon, doğum tarihi, kan grubu ve adres ile hasta kaydı |
| **Kan Grubuna Göre Arama** | Kayıtları seçilen kan grubuna göre filtreleme |
| **Güncelle ve Sil** | Tablodan kayıt seçip düzenleme, onaylı silme, soyada göre arama |

Tüm ekranlar ortak bir tema (`Tema.cs`) ile biçimlendirilir: kırmızı başlık şeridi, beyaz kartlar, düz (flat) düğmeler ve düzenli tablolar.

## Kullanılan Teknolojiler

- C# · .NET Framework 4.7.2 · Windows Forms
- Microsoft SQL Server (Express) · `System.Data.SqlClient`
- Parametreli SQL sorguları (SQL Injection'a karşı)
- Costura.Fody (tek .exe olarak paketleme)

## Kurulum

1. Depoyu klonlayın ve `WindowsFormsApp13.slnx` dosyasını Visual Studio ile açın.
2. SQL Server'da `KanTakipDB` adında bir veritabanı oluşturup `database/KanTakipDB.sql` betiğini çalıştırın.
3. `WindowsFormsApp13/App.config` içindeki bağlantı cümlesinde `Data Source` kısmını kendi SQL Server adınızla değiştirin:
   ```xml
   <add name="KanTakipDB" connectionString="Data Source=BILGISAYAR_ADI\SQLEXPRESS;Initial Catalog=KanTakipDB;Integrated Security=True;TrustServerCertificate=True;" />
   ```
4. NuGet paketlerini geri yükleyip (`Restore NuGet Packages`) projeyi çalıştırın (F5).

## Proje Yapısı

```
WindowsFormsApp13/
├── Form10.cs        → Giriş ekranı (başlangıç formu)
├── Form1.cs         → Donör kayıt (Donor_kayit)
├── Form2.cs         → Bağışçılar
├── Form4.cs         → Hastalar
├── Form7.cs         → Kan grubuna göre arama
├── Form6.cs         → Güncelle ve sil
├── Tema.cs          → Ortak renkler, yazı tipleri ve kontrol biçimlendirme
├── Veritabani.cs    → Bağlantı cümlesini App.config'ten okur
└── App.config       → Veritabanı bağlantı ayarı
```
