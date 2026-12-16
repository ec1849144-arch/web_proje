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

## Dördüncü gün

Admin panelindeki Klinik yönetimi ekranından hizmet adını, süresini ve ücretini düzenleyebilirsiniz. Hekim profili oluşturmak için önce bir üyeye Veteriner yetkisi verin. Hekim ekle ekranında hesabı, uzmanlık alanlarını ve verdiği hizmetleri seçin. Profil silinince hesaba ait üyelik devam eder.

Haftalık çalışma planında önce klinik için bir gün ve saat aralığı ekleyin. Ardından aynı gün içinde bir hekim için uygun saatleri tanımlayın. Öğle arası için iki ayrı aralık ekleyebilirsiniz. Saati değiştirmek için eski aralığı kaldırıp yenisini ekleyin. Klinik aralığını kaldırmadan önce bağlı hekim saatlerini kaldırın.

Örnek kontrol için pazartesi kliniğe 09.00–18.00, hekime 10.00–12.00 girin. Aynı hekim için 11.00–13.00 çakışma, 17.00–19.00 ise çalışma saati uyarısı vermelidir.

## Beşinci gün

Üye hesabıyla giriş yapıp **Hayvanlarım ve aşı takvimi** bağlantısını açın. Birden fazla hayvan ekleyebilir, bilgilerini düzenleyebilir ve her hayvanın aşı geçmişini yönetebilirsiniz. Sonraki doz isteğe bağlıdır. Aynı adla daha yeni bir uygulama girildiğinde önceki kaydın hatırlatması kapanır. Hayvanı silmek ona ait aşıları da siler.

Sahip bilgisi oturumdan alınır. Erişim kontrolünü denemek için bir üye hesabında hayvan düzenleme adresini kopyalayın. Başka bir üye hesabında aynı adresi açtığınızda 404 yanıtı almalısınız.

## Altıncı gün

Üye hesabında **Randevu al ve taleplerimi gör** bağlantısını açın. Hayvan kaydı, hizmetle eşleştirilmiş bir hekim ve aynı gün için klinik ve hekim saatleri gerekir. Tarih ve hizmeti seçip **Hekimleri göster** düğmesine basın. Ekran haftalık çalışma aralıklarını gösterir. Kesin uygunluk gönderim sırasında Türkiye saatine göre kontrol edilir.

RandevuServisi, hayvanın sahipliğini, hekim yetkinliğini ve hizmetin tamamının çalışma aralığına sığmasını denetler. Bekleyen talepler de süreyi ayırır. Örneğin 10.00–10.30 için kayıt varsa aynı hekim veya hayvan için 10.15 reddedilir. Diğer koşullar uygunsa 10.30 kabul edilir. Ücret ve süre talep anındaki değerleriyle saklanır.

## Yedinci gün

Üye, Randevularım ekranında kendi bekleyen talebinin tarihini ve saatini değiştirebilir. Bekleyen ve reddedilen talepler silinebilir. Değişiklikte hizmetin kayıtlı süresiyle müsaitlik yeniden kontrol edilir.

Ana sayfadaki Randevu yönetimi ekranında yönetici tüm talepleri, veteriner kendi taleplerini görür. Başlangıçtan önce onay verilebilir. Ret işlemi ayrılan saati serbest bırakır. Randevu başladığında ilgili veteriner muayene notunu girerek onaylı kaydı tamamlar. Hayvan sahibi notu Taleplerim bölümünde görür.

Denemek için birkaç dakika sonrasına bir talep oluşturun. Hekim hesabıyla onaylayın. Başlangıç saatinde sayfayı yenileyin, notu girip muayeneyi tamamlayın. Üye hesabından notu kontrol edin.

## Sekizinci gün — Aşı geçmişi REST API’si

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

## Dokuzuncu gün — MCP sunucusu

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
