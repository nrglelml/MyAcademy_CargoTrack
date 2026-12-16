# MyAcademy CargoTrack

ASP.NET Core MVC (.NET 8) ve N-katmanlı mimari ile geliştirilmiş, rol bazlı kurumsal kargo takip sistemi.

Uygulama yalnızca kayıt ekleyip listeleyen bir CRUD projesi değildir. Bir kargonun şubede kabul edilmesinden alıcıya teslimine (ya da göndericiye iadesine) kadar geçen tüm süreci gerçek operasyon kurallarıyla işletir:

- Durum geçişleri, fiyat, tahmini teslim tarihi, teslimat kodu ve iade kuralları **Business katmanında** uygulanır.
- Admin, şube müdürü ve müşteri **yalnızca yetkili oldukları veriyi** görür.
- Her rolün kendine ait, veritabanından beslenen bir **dashboard'u** vardır.

<p align="center">
  <img src="https://github.com/user-attachments/assets/0c1f07ca-cbc8-46bb-8609-5685e294b9a2" alt="CargoTrack ana sayfa" width="860">
</p>

---

## İçindekiler

- [Ekran görüntüleri](#ekran-görüntüleri)
- [Özellikler](#özellikler)
- [Mimari](#mimari)
- [Kargo yaşam döngüsü ve iş kuralları](#kargo-yaşam-döngüsü-ve-iş-kuralları)
- [Yetkilendirme ve veri güvenliği](#yetkilendirme-ve-veri-güvenliği)
- [Raporlama ve dashboard](#raporlama-ve-dashboard)
- [Teknik beklentiler](#teknik-beklentiler)
- [Kurulum](#kurulum)
- [Demo hesaplar ve örnek veri](#demo-hesaplar-ve-örnek-veri)
- [Testler](#testler)

---

## Ekran görüntüleri

> Görsellere tıklayarak tam boyutta açabilirsiniz.

### Herkese açık site

<table>
  <tr>
    <th>Kargo takip</th>
    <th>Takip sonucu</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/0192445c-14a5-47d3-a636-c5899f8c474c" alt="Kargo takip" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/001932d7-351f-4f28-a025-f751e0fdc474" alt="Takip sonucu" width="420"></td>
  </tr>
  <tr>
    <th>Şubelerimiz</th>
    <th>Hakkımızda</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/7bd27396-58be-4270-9e51-83a88c5050c4" alt="Şubelerimiz" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/f5368dfb-1d84-49da-9a1d-b0124413dd7c" alt="Hakkımızda" width="420"></td>
  </tr>
  <tr>
    <th>Kayıt ol</th>
    <th>Giriş</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/47da3dde-5887-404e-995f-c3a853caa0ea" alt="Kayıt ol" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/599ba451-5aca-4d4d-9a1a-4dc07960f5d1" alt="Giriş" width="420"></td>
  </tr>
  <tr>
    <th>Sayfa bulunamadı (404)</th>
    <th>Yetkisiz erişim (403)</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/a54e0520-4281-4cbd-bb36-0c7727f22c5a" alt="Sayfa bulunamadı (404)" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/07999ca2-8d01-4624-befa-d823753104d3" alt="Yetkisiz erişim (403)" width="420"></td>
  </tr>
</table>

### Admin paneli

<table>
  <tr>
    <th>Panel</th>
    <th>Performans raporları</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/54284520-bae1-4deb-a34c-cb052e15d53c" alt="Panel" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/879a5ecf-8b48-4ec1-8409-6ceaef3fbac6" alt="Performans raporları" width="420"></td>
  </tr>
  <tr>
    <th>Raporlar: şube ve personel performansı</th>
    <th>İşlem kayıtları (audit log)</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/a361ad19-0531-4837-aeef-466d7b0615bc" alt="Raporlar: şube ve personel performansı" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/efc867b5-3653-43ce-b5e4-6490d4cc8ece" alt="İşlem kayıtları (audit log)" width="420"></td>
  </tr>
  <tr>
    <th>Şubeler</th>
    <th>Transfer merkezleri</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/79e473d1-37dc-4b5b-b6be-1bf8f9d6cb66" alt="Şubeler" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/1823a1a8-2307-4b57-8ec2-18dabee5dc5f" alt="Transfer merkezleri" width="420"></td>
  </tr>
  <tr>
    <th>Personel</th>
    <th>Kullanıcılar ve roller</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/73898756-f61e-421c-a124-8ee913b30571" alt="Personel" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/1ec7efd0-ad48-4944-8554-9d73e7af9760" alt="Kullanıcılar ve roller" width="420"></td>
  </tr>
  <tr>
    <th>Fiyat kuralları</th>
    <th>Tüm kargolar (şube seçimi)</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/50226fc9-a855-4823-b111-f20b42136cdc" alt="Fiyat kuralları" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/a978cc97-7e21-43de-a6d9-e56f7b2164e6" alt="Tüm kargolar (şube seçimi)" width="420"></td>
  </tr>
</table>

<details>
<summary>Admin: diğer ekranlar (sorunlu kargolar, dağıtımdakiler)</summary>
<br>

<table>
  <tr>
    <th>Sorunlu kargolar</th>
    <th>Dağıtımdaki kargolar</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/c986d261-37b7-4900-a8ab-d00a40329b1e" alt="Sorunlu kargolar" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/a9150c6a-0337-4e02-8041-ab7eb4a447d1" alt="Dağıtımdaki kargolar" width="420"></td>
  </tr>
</table>

</details>

### Şube müdürü (Manager) paneli

<table>
  <tr>
    <th>Şube paneli</th>
    <th>Günlük operasyon</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/80c0df70-c1ae-4ca5-ab35-649fa844103c" alt="Şube paneli" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/fff87213-946f-4b51-b700-fc2ef1537bed" alt="Günlük operasyon" width="420"></td>
  </tr>
  <tr>
    <th>Yeni kargo kabul</th>
    <th>Kargo detayı ve işlemler</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/2dea549d-319e-4b06-8e9a-3ee8f3b4aed1" alt="Yeni kargo kabul" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/065fd015-6a55-492a-a20e-4ced26118281" alt="Kargo detayı ve işlemler" width="420"></td>
  </tr>
  <tr>
    <th>Şube kargoları</th>
    <th>Sorunlu kargolar</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/5fbae811-3cac-4b4f-8ab2-3eb98fd5e750" alt="Şube kargoları" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/b2bad53a-b757-4e2c-93a8-6b984b04585f" alt="Sorunlu kargolar" width="420"></td>
  </tr>
  <tr>
    <th>Dağıtımdaki kargolar</th>
    <th>Yazdırılabilir kargo etiketi (A6 + QR)</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/5ed37e6d-34c6-4b0c-b90d-566504320622" alt="Dağıtımdaki kargolar" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/f48684f2-4f53-4912-82c7-8149ee08521e" alt="Yazdırılabilir kargo etiketi (A6 + QR)" width="300"></td>
  </tr>
  <tr>
    <th colspan="2">Teslimat kodu ile teslim ve başarısız teslimat kaydı</th>
  </tr>
  <tr>
    <td colspan="2" align="center"><img src="https://github.com/user-attachments/assets/5c68bc72-b2ca-49e4-ab70-7c5dc6627b76" alt="Teslimat kodu ile teslim ve başarısız teslimat kaydı" width="860"></td>
  </tr>
</table>

### Müşteri (User) paneli

<table>
  <tr>
    <th>Kargolarım</th>
    <th>Kargo detayı</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/2f567d77-b5a7-4b4a-91d3-2dc0c0257d07" alt="Kargolarım" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/28001758-b9ed-4818-9c41-1fc12d75e5ad" alt="Kargo detayı" width="420"></td>
  </tr>
</table>

<details>
<summary>Kargolarım: gönderdiklerim, bana gelenler, geçmiş</summary>
<br>

<table>
  <tr>
    <th>Gönderdiklerim</th>
    <th>Bana gelenler</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/d1458ea8-d201-4eed-85f4-b21c9961be79" alt="Gönderdiklerim" width="420"></td>
    <td align="center"><img src="https://github.com/user-attachments/assets/142e680a-cf05-4e22-b81f-7cc87efeba49" alt="Bana gelenler" width="420"></td>
  </tr>
  <tr>
    <th>Geçmiş teslimatlar</th>
  </tr>
  <tr>
    <td align="center"><img src="https://github.com/user-attachments/assets/ca1193e7-a22d-4961-9391-e4112949cd2f" alt="Geçmiş teslimatlar" width="420"></td>
  </tr>
</table>

</details>

---

## Özellikler

### Herkese açık site
- **Takip numarasıyla sorgulama.** Giriş gerektirmez. Takip numarası `MYC-2026-849251` biçimindedir; biçimi hatalı numara veritabanı sorgulanmadan reddedilir.
- **Takip sonucu.** Güncel durum, ilerleme çubuğu, hareket zaman çizelgesi ve tahmini teslim tarihi gösterilir. Gecikme ve iade durumları ayrıca vurgulanır.
- **Kişisel veri gizlenir.** Takip sayfasında gönderici/alıcı adı, telefon, adres ve personel bilgisi yoktur.
- **Son sorgulananlar.** Tarayıcıda (çerezde) en fazla 5 kayıt tutulur ve her açılışta güncel durumla listelenir.
- **Diğer sayfalar.** Şehre göre gruplu şube listesi, Hakkımızda, giriş, kayıt ve özel hata sayfaları (404, 403, iş kuralı hatası, 500).

### Admin – sistem yöneticisi
- **Panel.** Toplam, aktif ve geciken kargo; teslimat ve zamanında teslim oranı; aktif şube ve personel; son 7 günlük trafik grafiği; durum dağılımı; en yoğun 5 şube.
- **Performans raporları.** Tarih aralığı seçilebilir (son 7 gün, son 30 gün, bu ay).
- **Tanımlar.** Şube, transfer merkezi ve personel yönetimi. Personel şubeye ya da transfer merkezine bağlanır. Şube müdürü atandığında Manager rolü otomatik verilir.
- **Kullanıcılar.** Kullanıcı listesi ve rol atama.
- **Fiyatlar.** Mesafe × teslimat tipi kuralları ve ek hizmet ücretleri.
- **İşlem kayıtları (audit log).** Eski ve yeni değerleriyle tutulur.
- **Tüm kargolar.** Manager ekranlarını herhangi bir şube için açabilir.

### Manager – şube müdürü
- **Panel.** Bugün kabul edilen, gelen, dağıtımdaki ve teslim edilen kargolar; geciken ve sorunlu kargolar; son hareketler.
- **Yeni kargo kabul.** Telefonla kayıtlı müşteri bulunur ve bilgileri otomatik dolar. Ücret kabulden önce hesaplanabilir; desi ölçüler girildikçe gösterilir.
- **Kargo detayı.** Adım çubuğu, hareket geçmişi, hareket girişi, teslimat kodu ile teslim ve başarısız teslimat kaydı.
- **Günlük operasyon.** Çıkış bekleyen, dağıtıma çıkacak, dağıtımda, iade edilecek ve bugün teslim edilen kuyruklar. Her kuyrukta en acil kargo üstte.
- **Şube kargoları listesi.** Giden/gelen ayrımı, durum, gecikme ve sorunlu kargo filtreleri, arama ve sayfalama.
- **Kargo etiketi.** Yazdırılabilir A6 etiket; QR okutulunca takip sayfası açılır.

### User – müşteri
- **Kargolarım.** Bana gelen ve gönderdiğim aktif kargo sayıları, sıradaki teslimat kartı, gönderdiklerim/bana gelenler ve yolda/geçmiş ayrımı, arama.
- **Kargo detayı.** Adım çubuğu ve zaman çizelgesi. Kargo dağıtımdaysa alıcı 6 haneli teslimat kodunu burada görür.

---

## Mimari

### Katmanlar

| Proje | Sorumluluk |
| --- | --- |
| `CargoTrack.Entity` | Entity sınıfları, ilişkiler, enum'lar, ortak `BaseEntity` (Id, CreatedDate, UpdatedDate, IsDeleted) |
| `CargoTrack.DTO` | UI ile Business arasındaki veri taşıma modelleri. View'lara entity gönderilmez. |
| `CargoTrack.DataAccess` | EF Core `AppDbContext`, Fluent API konfigürasyonları, `IRepository<T>` / `GenericRepository<T>`, domain repository'leri, Unit of Work, migration'lar, temel seed |
| `CargoTrack.Business` | Her domain için özel servis (generic servis yok), iş kuralları (`Rules`), Mapster dönüşümleri, FluentValidation kuralları, demo verisi |
| `CargoTrack.WebUI` | MVC controller'lar, Admin / Manager / User area'ları, view'lar, ViewComponent'ler, partial view'lar, global hata yönetimi |
| `CargoTrack.Tests` | xUnit + Moq birim testleri (iş kuralları, fiyat ve iş akışı servisleri) |

### İstek akışı

```mermaid
flowchart LR
    A[Controller] -->|DTO| B[Service]
    B -->|iş kuralları<br/>Rules| B
    B -->|Mapster| C[Repository]
    C -->|EF Core| D[(SQL Server)]
    B -->|DTO| A
    A --> E[View / ViewComponent]
```

- Controller'lar yalnızca isteği alır, servisi çağırır ve sonucu view'a verir. Controller içinde iş kuralı veya Mapster dönüşümü yoktur.
- Doğrulama FluentValidation ile yapılır; kurallar Business katmanındadır ve otomatik doğrulama ile çalışır.
- Servisler ihlal edilen iş kuralında `BusinessRuleException` fırlatır. Bulunamayan kayıtta `NotFoundException`, yetkisiz erişimde `ForbiddenException` kullanılır.

### Business katmanındaki iş kuralları (`CargoTrack.Business/Rules`)

| Sınıf | Görev |
| --- | --- |
| `CargoStatusTransitions` | Durum makinesi: hangi durumdan hangisine geçilebileceği, en fazla deneme sayısı (3) |
| `CargoMeasurement` | Desi ve ücretlendirilecek ağırlık hesabı |
| `DistanceResolver` | Gönderici ve varış şehrine göre mesafe tipi: şehir içi, bölge içi, bölgeler arası |
| `SlaCalculator` | Tahmini teslim tarihi (pazar günleri sayılmaz) |
| `DeliveryCodeGenerator` | 6 haneli teslimat kodu |
| `TrackingNumberGenerator` | Benzersiz `MYC-YYYY-NNNNNN` takip numarası |

Kurallar statik ve test edilebilir sınıflardır. Servisler (`CargoService`, `CargoWorkflowService`, `CargoPricingService`, ...) bunları kullanır; demo verisi de aynı kurallarla üretilir.

---

## Kargo yaşam döngüsü ve iş kuralları

### Durum akışı

```mermaid
stateDiagram-v2
    [*] --> Oluşturuldu
    Oluşturuldu --> GöndericiŞubesinde
    GöndericiŞubesinde --> TransferMerkezinde
    GöndericiŞubesinde --> VarışŞubesinde: şehir içi / doğrudan
    TransferMerkezinde --> TransferMerkezinde: başka merkeze aktarma
    TransferMerkezinde --> VarışŞubesinde
    VarışŞubesinde --> DağıtımaÇıktı
    DağıtımaÇıktı --> TeslimEdildi: teslimat kodu doğrulandı
    DağıtımaÇıktı --> TeslimEdilemedi
    TeslimEdilemedi --> DağıtımaÇıktı: yeniden dağıtım
    TeslimEdilemedi --> İadeSürecinde: 3. başarısız deneme
    İadeSürecinde --> GöndericiyeİadeEdildi
    TeslimEdildi --> [*]
    GöndericiyeİadeEdildi --> [*]
```

- **Kontrollü geçiş.** Durumlar serbestçe değiştirilemez. Ekranda yalnızca izin verilen sonraki durumlar listelenir; servis her geçişi ayrıca doğrular.
- **Hareket kaydı.** Her durum değişikliği bir `CargoMovement` kaydı oluşturur: eski ve yeni durum, tarih, açıklama, şube veya transfer merkezi, işlemi yapan personel. Hareket geçmişi silinmez.
- **Şube kontrolü.** Manager yalnızca gönderici ya da varış şubesi kendi şubesi olan kargolar üzerinde işlem yapabilir (`CargoAccessGuard`).
- **Ayrı akışlar.** "Teslim Edildi" ve "Teslim Edilemedi" durumlarına genel durum değiştirme ekranından geçilmez. Bunların kendi akışları var: teslimat kodu doğrulama ve başarısız teslimat kaydı.

### Transfer merkezi
Kargo iki şube arasında doğrudan gitmek zorunda değildir. Bir veya birden fazla transfer merkezinden geçebilir; geçtiği merkezler hareket kayıtlarından izlenir. Aynı şehir içindeki gönderi transfer merkezine uğramadan varış şubesine gidebilir.

### Dinamik fiyatlandırma (`CargoPricingService`)

```
Desi                     = En × Boy × Yükseklik / 3000
Ücretlendirilen ağırlık  = max(gerçek ağırlık, desi)
Ücret                    = Baz ücret
                         + (Ücretlendirilen ağırlık − Dahil ağırlık) × Ek kg ücreti
                         + Ek hizmetler (Sigorta, Kırılabilir ambalaj, SMS bilgilendirme)
```

- **Fiyat kuralının seçimi.** Kural, mesafe tipine (şehir içi, bölge içi, bölgeler arası; şehirler 7 coğrafi bölgeye ayrılır) ve teslimat tipine (standart, ekspres) göre belirlenir.
- **Yönetim.** Kurallar ve ek hizmet ücretleri Admin panelinden yönetilir. Pasif şubeye ya da şubeden, aktif fiyat kuralı olmayan güzergahta veya sunulmayan ek hizmetle kargo kabul edilmez.
- **Örnek.** `MYC-2026-849251` (bölgeler arası, standart) ücreti 222,00 ₺; bu hesap birim testlerde de doğrulanır.

### SLA ve tahmini teslimat
- **Otomatik hesap.** `EstimatedDeliveryDate`, kabul anında fiyat kuralındaki iş günü sayısıyla hesaplanır; pazar günleri sayılmaz.
- **Gecikme.** Süresi geçmiş ve teslim edilmemiş kargo "gecikmede" sayılır. Panellerde, listelerde ve raporlarda ayrıca gösterilir.
- **Zamanında teslimat oranı.** Raporlarda ölçülür.

### Teslimat kodu
- **Kod üretimi.** Kargo dağıtıma çıktığında 6 haneli kod üretilir. SMS gönderimi simüle edilir: kod Manager ekranında bilgi mesajı olarak görünür. Alıcı kodu kendi panelinde de görür.
- **Doğrulama.** Kod doğrulanmadan kargo "Teslim Edildi" durumuna geçemez. Teslimatta teslim alan kişi ve teslim eden personel kaydedilir.

### Sorunlu kargo ve iade
- **Başarısız teslimat.** Gerekçesi (adres hatalı, alıcı yok, hasarlı, reddedildi, ...), deneme numarası, tarih ve personel bilgisiyle `DeliveryException` olarak kaydedilir.
- **Otomatik iade.** 3. başarısız denemeden sonra kargo kendiliğinden iade sürecine alınır.

### Takip numarası ve QR
- **Takip numarası.** Her kargo benzersiz bir `MYC-YYYY-NNNNNN` numarası alır.
- **Etiket ve QR.** Manager kargo detayından A6 kargo etiketi yazdırır. Etiketteki QR kod (QRCoder ile üretilir) okutulunca herkese açık takip sayfası açılır.

---

## Yetkilendirme ve veri güvenliği

ASP.NET Core Identity ile üç rol vardır: `Admin`, `Manager` ve `User`. Rol kontrolü yalnızca menüleri gizlemekten ibaret değildir; veriler sorgu seviyesinde filtrelenir.

| Rol | Gördüğü veri |
| --- | --- |
| Admin | Her şey; Manager ekranlarında istediği şubeyi seçebilir |
| Manager | Yalnızca bağlı olduğu şubeden çıkan ve şubeye gelen kargolar. Başka şubenin kargo id'si elle girilse bile erişim reddedilir. |
| User | Yalnızca göndericisi veya alıcısı olduğu kargolar (müşteri kaydı hesabına bağlıdır) |

- **Kimlik bağlamı.** Area controller'ları `[Authorize(Roles = ...)]` ile korunur. Servisler kullanıcı ve şube bağlamını `ICurrentUserService` üzerinden alıp sorguya ekler.
- **Formlar.** Veri değiştiren tüm formlarda antiforgery token zorunludur. Silme işlemleri yalnızca POST ile yapılır ve onay penceresi gösterir.
- **Giriş ve kayıt.** Girişte `returnUrl` yalnızca site içi adreslere yönlendirir. Identity hata mesajları Türkçedir.

---

## Raporlama ve dashboard

Dashboard kartları ve grafikleri veritabanından dinamik sorgularla üretilir ve **ViewComponent** ile partial view'lar üzerinden gösterilir:

| Bileşen | Tür | Kullanıldığı yer |
| --- | --- | --- |
| `StatusChart` | ViewComponent (halka grafik) | Admin ve Manager paneli |
| `DailyCargoChart` | ViewComponent (sütun grafik) | Admin paneli |
| `PanelMenu` | ViewComponent | Rol ve area'ya göre yan menü |
| `UserMenu` | ViewComponent | Site ve panel üst menüsü |
| `_StatCard`, `_PageHeader`, `_EmptyState`, `_CargoStatusBadge`, `_CargoSteps`, `_Pagination` | Partial view | Tüm paneller |

**Performans raporları** (Admin › Raporlar, tarih aralığı seçilebilir):
- En çok kargo gönderen ve en çok teslimat yapan şube
- Şubelere göre günlük işlem hacmi ve teslimat başarı oranı
- En çok geciken kargoya sahip şubeler
- Personel bazında teslimat, başarısız teslimat ve günlük işlem sayısı
- Ortalama teslimat süresi, zamanında teslimat oranı ve iade oranı

**Audit log** şu alanları tutar: kullanıcı, işlem türü, entity, entity id, tarih ve açıklama. Durum değişiklikleri, personel, fiyat ve rol işlemleri eski ve yeni değerleriyle (JSON) kaydedilir.

---

## Teknik beklentiler

| Beklenti | Uygulama |
| --- | --- |
| Async repository metotları | `IRepository<T>` / `GenericRepository<T>` ve domain repository'leri tamamen async |
| Dependency Injection | Katman başına `Add...Services` kayıt metotları |
| DTO kullanımı | View'lara yalnızca DTO ve view model gider |
| Mapster | Dönüşümler ve `MapsterConfig` Business katmanında |
| FluentValidation | Create/Update DTO'ları için kurallar; otomatik doğrulama ve Türkçe mesajlar |
| ASP.NET Core Identity | `AppUser` / `AppRole` (Guid anahtar), Türkçe hata mesajları |
| Role Based Authorization | Area bazlı `[Authorize]` ve servis seviyesinde veri filtresi |
| ViewComponent / Partial View | Yukarıdaki tablo |
| Global Exception Handling | `GlobalExceptionHandler : IExceptionHandler`: hata türüne göre 404 / 403 / 400 / 500 sayfası; fetch isteklerine `ProblemDetails` JSON |
| Pagination | `PagedResult<T>` ve filtreleri koruyan `_Pagination` partial'ı |
| Search ve Filtering | Kargo, şube ve audit log listelerinde arama ve filtre |
| Soft Delete | `IsDeleted` ve global query filter; silme işlemi `SaveChanges` sırasında soft delete'e çevrilir |
| CreatedDate / UpdatedDate | `SaveChanges` sırasında otomatik doldurulur |
| Audit Log | `AuditLogService`; durum değişikliği, fiyat, personel ve rol işlemleri |

---

## Kurulum

**Gereksinimler:** .NET 8 SDK, SQL Server (LocalDB yeterli), Visual Studio 2022 veya `dotnet` CLI.

1. **Depoyu klonlayın:**
   ```bash
   git clone https://github.com/nrglelml/MyAcademy_CargoTrack.git
   cd MyAcademy_CargoTrack
   ```
2. **Ayar dosyasını oluşturun.** `CargoTrack.WebUI/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın. Bağlantı dizesini kendi SQL Server'ınıza göre düzenleyin:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CargoTrackDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
3. **Uygulamayı çalıştırın:**
   ```bash
   dotnet run --project CargoTrack.WebUI
   ```
   İlk açılışta veritabanı hazırlanır:
   - Migration'lar otomatik uygulanır.
   - Şehirler (7 bölgeye ayrılmış), fiyat kuralları, ek hizmet ücretleri, roller ve admin hesabı eklenir.
   - `Seed:SeedSampleData` `true` ise demo verisi de oluşturulur.

Veritabanını sıfırlamak için:

```bash
dotnet ef database drop -p CargoTrack.DataAccess -s CargoTrack.WebUI
```

Ardından uygulamayı yeniden başlatın.

> Canlı ortamda `Seed:AdminUser:Password` değerini değiştirin ve `SeedSampleData` ayarını `false` yapın.

---

## Demo hesaplar ve örnek veri

| Rol | Kullanıcı adı | Şifre | Not |
| --- | --- | --- | --- |
| Admin | `admin` | `Admin123!` | `Seed:AdminUser` ayarından |
| Manager | `mudur.kadikoy` | `Manager123!` | Kadıköy Şubesi müdürü |
| Manager | `mudur.<şube>` | `Manager123!` | Diğer şube müdürleri (Admin › Personel) |
| User | `ornek.gonderici` | `User123!` | Örnek kargonun göndericisi |
| Personel | `gise.<şube>`, `kurye.<şube>`, `transfer.<merkez>` | `Personel123!` | Panel rolü yoktur; hareketlerde "işlemi yapan" olarak görünür |

**Demo verisi** (`DemoDataSeeder`):
- 12 şube ve 4 transfer merkezi
- Yaklaşık 40 personel ve 40 müşteri
- Son 45 güne yayılmış yaklaşık 200 kargo: teslim edilen, geciken, başarısız denemesi olan, iade edilen kargolar dahil

Veri sabit bir tohumla (seed) üretilir; her kurulumda aynı çıkar. Örnek takip numarası: **`MYC-2026-849251`** (transfer merkezinde, 222,00 ₺).

---

## Testler

`CargoTrack.Tests` projesi xUnit ve Moq ile iş kurallarını ve servisleri test eder:

| Test sınıfı | Kapsam |
| --- | --- |
| `CargoMeasurementTests` | Desi ve ücretlendirilecek ağırlık, yuvarlama |
| `DistanceResolverTests` | Şehir içi, bölge içi ve bölgeler arası |
| `SlaCalculatorTests` | Tahmini teslim tarihi, pazar günü atlama |
| `CargoStatusTransitionsTests` | İzin verilen ve verilmeyen geçişler, son durumlar |
| `CodeFormatTests` | Takip numarası ve teslimat kodu biçimi |
| `CargoPricingServiceTests` | Case örneği (222 ₺), dahil ağırlık, aynı ek hizmetin bir kez ücretlenmesi, sunulmayan hizmet, pasif şube, eksik fiyat kuralı |
| `CargoWorkflowServiceTests` | Geçerli ve geçersiz durum değişikliği, doğru ve yanlış teslimat kodu, 3. denemede otomatik iade, yeniden dağıtımda yeni kod |

```bash
dotnet test
```

---

## Proje yapısı

```
MyAcademy_CargoTrack
├── CargoTrack.Entity          # Entities, Enums, Common (BaseEntity)
├── CargoTrack.DTO             # DTOs (Cargos, Branches, Dashboard, Reports, ...)
├── CargoTrack.DataAccess      # Context, Configurations, Repositories, UnitOfWorks, Migrations, Seed
├── CargoTrack.Business        # Services, Rules, Validators, Mappings, Exceptions, Seed (demo verisi)
├── CargoTrack.WebUI
│   ├── Areas/Admin            # Panel, raporlar, tanımlar, kullanıcılar, audit log
│   ├── Areas/Manager          # Şube paneli, kargolar, kabul, detay, günlük operasyon, etiket
│   ├── Areas/User             # Kargolarım, kargo detay
│   ├── Controllers            # Herkese açık sayfalar, giriş/kayıt, hata sayfaları
│   ├── ViewComponents         # StatusChart, DailyCargoChart, PanelMenu, UserMenu
│   ├── ExceptionHandling      # GlobalExceptionHandler
│   └── wwwroot                # panel.css, panel.js, görseller
└── CargoTrack.Tests           # Rules ve Services testleri
```

**Arayüz:**
- Herkese açık sayfalar, giriş ve kayıt Tailwind CSS ile hazırlanmıştır.
- Paneller Bootstrap 5 üzerine aynı renk ve yazı tipiyle temalanmıştır.
- Grafikler Chart.js ile çizilir ve yalnızca grafik bulunan sayfada yüklenir.
