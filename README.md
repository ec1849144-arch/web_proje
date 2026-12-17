# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- Öğrenci numarası: b241210373
- Adı soyadı: Emir Faruk Çoban
- Ders grubu: B
- GitHub bağlantısı: https://github.com/ec1849144-arch/web_proje

## Pati Veteriner Kliniği

Tek klinik için geliştirdiğim bu uygulamada hayvan sahibi, evcil hayvanlarını kaydeder, aşı geçmişini inceler ve uygun bir hekimden randevu ister. Hekim kendi randevularını yönetir. Yönetici hizmetleri, çalışma saatlerini ve hekim hesaplarını düzenler.

![Klinik ana sayfası ve hizmet ücretleri](docs/ana.png)

## Kurulum

.NET 10 SDK kurulu bir bilgisayarda depoyu indirin. Proje klasöründe aşağıdaki komutları çalıştırın.

```sh
dotnet restore
dotnet run
```

Tarayıcıda http://localhost:5083 adresini açın. İlk çalıştırmada EF Core klinik veritabanına migration işlemlerini uygular. Identity veritabanı ayrı oluşturulur. Yerel Development profilinde yönetici hesabı `b241210373@sakarya.edu.tr` adresiyle açılır. Giriş için ders yönergesindeki yönetici şifresini kullanın.

### Deneme akışı

1. İki ayrı hesap oluşturun. Yönetici panelinden birine Veteriner yetkisi verin. Bu hesap yeniden giriş yaptığında rol etkinleşir.
2. Klinik yönetiminde hekim profili oluşturup veteriner hesabını ve verdiği hizmetleri seçin. Aynı gün için önce kliniğe, ardından hekime çalışma aralığı ekleyin.
3. Diğer üye hesabından hayvan ve aşı kaydı ekleyin. Hekimin çalıştığı bir günde gelecek bir saat için talep gönderin.
4. Hekim veya yönetici talebi onaylayabilir ya da reddedebilir. Randevu başladığında ilgili hekim muayene notunu kaydederek randevuyu tamamlar. Üye notu kendi randevularında görür.

## Veritabanı modeli

`klinik.db` klinik kayıtlarını, `uyelik.db` Identity hesaplarını ve rollerini tutar. Diyagramdaki kesikli hesap ilişkileri uygulama katmanında kullanıcı kimliğiyle kurulur. Diğer ilişkileri SQLite yabancı anahtarları korur.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : alir
    AspNetRoles ||--o{ AspNetUserRoles : atanir
    AspNetUsers ||..o{ Hayvanlar : sahip
    AspNetUsers ||..o| Hekimler : hesap
    Hayvanlar ||--o{ Asilar : kayit
    Hekimler ||--o{ Yetkiler : sunar
    Hizmetler ||--o{ Yetkiler : kapsar
    Hekimler o|--o{ Saatler : mesai
    Hayvanlar ||--o{ Randevular : hasta
    Hekimler ||--o{ Randevular : hekim
    Hizmetler ||--o{ Randevular : hizmet
    Hayvanlar {
        int Id PK
        string SahipId
        string Ad
        string Tur
        string Irk
        date Dogum
        decimal Kilo
    }
    Asilar {
        int Id PK
        int HayvanId FK
        string Ad
        date Tarih
        date SonrakiDoz
    }
    Hekimler {
        int Id PK
        string Hesap UK
        string Ad
        string Uzmanlik
    }
    Hizmetler {
        int Id PK
        string Ad
        int SureDakika
        decimal Ucret
    }
    Yetkiler {
        int HekimId PK,FK
        int HizmetId PK,FK
    }
    Saatler {
        int Id PK
        int HekimId FK
        int Gun
        time Baslangic
        time Bitis
    }
    Randevular {
        int Id PK
        int HayvanId FK
        int HizmetId FK
        int HekimId FK
        datetime Baslangic
        datetime Bitis
        decimal Ucret
        int SureDakika
        string Durum
        string MuayeneNotu
        int Surum
    }
```

Yetkiler tablosu hekimlerle hizmetler arasındaki çoktan çoğa ilişkiyi kurar. Saatler tablosunda HekimId boşsa kayıt kliniğin çalışma aralığıdır. Randevu oluşturulurken adlar, süre ve ücret o andaki değerleriyle saklanır. Sürüm alanı eski bir ekran üzerinden yapılan değişikliğin güncel kararı ezmesini önler.

## Randevu ve yetkilendirme

Hizmet süresi hem klinik hem hekim çalışma aralığına sığmalıdır. İki aralık, her birinin başlangıcı diğerinin bitişinden önceyse çakışır. Örneğin 10.00–10.30 aralığı doluyken aynı hekim veya hayvan için 10.15 reddedilir, 10.30 kabul edilebilir. Bekleyen talepler saat ayırır. Reddedilen talepler saati serbest bırakır.

Üye kendi bekleyen talebinin zamanını değiştirebilir, bekleyen veya reddedilen taleplerini silebilir. Sahiplik denetimi oturumdaki kullanıcı kimliğiyle sunucuda yapılır.

![Hayvan bilgileri ve aşı filtresi](docs/hayvan.png)

![Hizmetler, hekim ve haftalık saatler](docs/klinik.png)

![Randevu talebi ve üyenin kayıtları](docs/randevu.png)

![Hekim ekranında onaylanan talep](docs/takvim.png)

## REST API


Üye hesabında **Hayvanlarım ve aşı takvimi** ekranını açın. Bir hayvanın aşı geçmişinde başlangıç ve bitiş tarihlerini seçip **Filtrele** düğmesine basın. İki sınır da dahildir. Bir alanı boş bırakırsanız yalnızca diğer sınır uygulanır. **Temizle** tüm kayıtları yeniden gösterir.

`GET /api/hayvanlar/{hayvanId}/asilar` oturumdaki üyeye ait hayvanın aşılarını uygulama tarihine göre en yeniden en eskiye sıralar. AsiServisi, LINQ ile sahiplik ve tarih filtrelerini uygular. AsiDto yalnızca aşı kimliğini, adını, uygulama ve sonraki doz tarihlerini içerir.

### Örnek istek

Aşağıdaki örnekte 3 yerine kendi hayvanınızın kimliğini kullanın. İsteği giriş yaptığınız tarayıcıda deneyebilirsiniz.

```http
GET /api/hayvanlar/3/asilar?baslangic=2026-01-01&bitis=2026-12-31 HTTP/1.1
Host: localhost:5083
```

### Örnek yanıt (200 OK)

```json
[
  {
    "id": 12,
    "ad": "Karma",
    "tarih": "2026-05-12",
    "sonrakiDoz": "2027-05-12"
  }
]
```

Eşleşme yoksa 200 ve boş liste döner. Geçersiz tarih veya ters aralık 400, oturum eksikliği 401, rol yetersizliği 403, bulunamayan veya başka üyeye ait hayvan 404 döndürür.

## MCP sunucusu

Uygulamayı çalıştırıp Üye hesabıyla giriş yapın. Ana sayfadan **MCP bağlantısı** ekranını açın. Buradaki hayvan ve hizmet numaraları oturumunuza ait örnekleri denemek içindir. **Anahtar oluştur** düğmesi 15 dakika geçerli bir Authorization değeri üretir. Anahtarı özel tutun ve ekran görüntüsünün dışında bırakın.

### MCP Inspector ile deneme

1. Node.js kurulu bir terminalde `npx -y @modelcontextprotocol/inspector` çalıştırın. Terminaldeki bağlantıyı açın.
2. Streamable HTTP seçip uygulamada gösterilen adresi girin. Varsayılan adres `http://localhost:5083/mcp` şeklindedir.
3. Özel HTTP başlığının adını `Authorization` yapın. Değerine uygulamanın verdiği `Bearer` ile başlayan metnin tamamını yapıştırın. Bağlanıp Tools bölümünde List Tools seçin.
4. Aşağıdaki örneklerde kendi kayıtlarınıza ait numaraları ve kliniğin açık olduğu gelecek bir tarihi kullanın. Son çağrı veritabanına bir talep ekler.

| Araç | Örnek girdiler | Sonuç |
|---|---|---|
| asi_takvimi | `{"hayvanId":1}` | Aşı geçmişi ve aynı isimli son uygulamaya göre yaklaşan dozlar |
| uygun_saatler | `{"hayvanId":1,"hizmetId":1,"tarih":"2027-01-04"}` | Hekim numaraları ve vardiya başlangıcından itibaren 15 dakika aralıklarla uygun saatler |
| randevu_olustur | `{"hayvanId":1,"hizmetId":1,"hekimId":1,"tarih":"2027-01-04","saat":"09:00"}` | Uygunluk tekrar kontrol edilir. Talep Bekliyor durumunda kaydedilir veya hata nedeni döner. |

Aşı aracı REST API ile AsiServisi sınıfını, randevu araçları MVC ile RandevuServisi sınıfını paylaşır. Üye kimliği doğrulanmış erişim anahtarından alınır. Çalışma saatleri Türkiye saatidir. 401 yanıtında yeni anahtar üretip bağlantı başlığını güncelleyin.

### MCP istemcisinden gerçek çağrılar

Aşağıdaki ekran görüntüsü, örnek kayıtlarla çalışan yerel test istemcisinin üç ayrı tools/call isteğini ve sunucudan aldığı yanıtları gösterir. 30 dakikalık muayene için seçilen saat, son çağrıda bekleyen talep olarak kaydedildi.

![MCP istemcisinde aşı takvimi, uygun saatler ve randevu oluşturma](docs/mcp.png)

## Kullanılan teknolojiler

ASP.NET Core MVC, .NET 10, C#, Entity Framework Core, SQLite, Identity, LINQ, ModelContextProtocol.AspNetCore, Bootstrap 5, HTML, CSS, JavaScript ve jQuery.

[Ana sayfa fotoğrafı · Unsplash](https://images.unsplash.com/photo-1450778869180-41d0601e046e)
