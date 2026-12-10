# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- Öğrenci numarası: [Öğrenci numaran]
- Adı soyadı: [Adın ve soyadın]
- Ders grubu: [Ders grubun]
- GitHub bağlantısı: [Deponun adresi]

## Projenin amacı

Bu projede ASP.NET Core MVC kullanarak bir veteriner kliniği için randevu ve hasta takip sistemi geliştireceğim. Hayvan sahipleri evcil hayvanlarını kaydedip randevu alabilecek. Veteriner hekimler randevuları onaylayabilecek, muayene notlarını ve aşı kayıtlarını sisteme girebilecek.

## İlk gün

MVC projesi ve kliniğin tanıtım sayfası hazır. .NET 10 SDK ile proje klasöründe `dotnet run` komutunu çalıştırıp terminalde görünen adresi açabilirsiniz.

## İkinci gün

SQLite bağlantısı ve ilk EF Core migration eklendi. Uygulama başlarken klinik.db oluşturulur. Ana sayfadaki hizmet tablosu örnek süre ve ücretleri bu veritabanından okur. İlk çalıştırmada NuGet paketlerini indirmek için internet gerekir.

## Üçüncü gün

ASP.NET Core Identity ile kayıt, giriş, çıkış ve Admin, Veteriner, Üye rolleri eklendi. Klinik verileri klinik.db içinde, hesaplar uyelik.db içinde tutulur.

İlk çalıştırmadan önce appsettings.json içindeki Odev → OgrenciNumarasi alanına öğrenci numaranı yaz. Visual Studio'da VeterinerKlinigi profilini çalıştır. Development profilinde oluşturulan yerel ders hesabına öğrenci numaranın sonuna @sakarya.edu.tr ekleyerek ve sau şifresiyle giriş yapabilirsin.

Üye ol bağlantısıyla kaydolduğunda Üye rolü atanır. Admin panelinde kayıtlı bir üyeye Veteriner yetkisi verilebilir. Yeni yetki, kullanıcının sonraki girişinde etkinleşir.
