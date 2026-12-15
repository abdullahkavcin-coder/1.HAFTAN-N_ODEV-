• CihazYoneticisi Sınıfı: Listeyi (_cihazlar) gizleyerek dışarıdan müdahaleyi önler ve tüm iş kurallarını kendi metotlarında toplar.
• _bildirimServisi Alanı: Doğrudan KonsolBildirimServisi olarak değil, IBildirimServisi arayüzü tipinde tanımlanmıştır.
• Constructor Enjeksiyonu: public CihazYoneticisi(IBildirimServisi bildirimServisi) yapıcı metodu sayesinde hangi bildirim servisinin kullanılacağı Main metodunda belirlenip içeri aktarılır.

Kod Üzerinde SOLID Prensipleri ve Kullanım Amaçları

• S - Tek Sorumluluk Prensibi (Single Responsibility Principle): Sınıfların görevlerini ayırarak her sınıfın yalnızca tek bir işten sorumlu olmasını sağlamak için kullanıldı. Program sınıfı sadece kullanıcıdan girdi alır ve menüyü gösterir. CihazYoneticisi sadece listeleme, ekleme ve açma/kapatma iş kurallarını yürütür. KonsolBildirimServisi ise sadece ekrana bildirim yazdırma işini üstlenir.
• O - Açık/Kapalı Prensibi (Open/Closed Principle): Mevcut çalışan kodları bozmadan sisteme yeni özellikler ekleyebilmek için kullanıldı. Yeni bir cihaz türü (örneğin AkilliPerde) veya yeni bir bildirim türü (SmsBildirimServisi) eklemek istediğinizde CihazYoneticisi sınıfındaki metotları değiştirmenize gerek kalmaz. Sadece Cihaz sınıfından veya IBildirimServisi arayüzünden türeyen yeni bir sınıf yazmanız yeterlidir.
• L - Liskov Yerine Geçme Prensibi (Liskov Substitution Principle): Alt sınıfların, miras aldıkları üst sınıfın yerine hiçbir hataya yol açmadan kullanılabilmesi için uygulandı. CihazYoneticisi içindeki private readonly List<Cihaz> _cihazlar; listesinde Lamba, Klima ve GuvenlikSistemi nesneleri bir arada tutulur. CihazAc veya CihazlariListele metotları cihazın türünü sorgulamadan ortak Ac() ve BilgileriGoster() metotlarını sorunsuzca çağırır.
• I - Arayüz Ayrımı Prensibi (Interface Segregation Principle): Cihazların yalnızca kendi yeteneklerine uygun metotları almasını sağlamak için kullanıldı. Parlaklık veya sıcaklık ayarı gerektiren Ayarla(int deger) metodu ana Cihaz sınıfına konulmak yerine IAyarlanabilir arayüzüne ayrıldı. Böylece ayar özelliği olmayan GuvenlikSistemi sınıfı gereksiz bir metodu uygulamak zorunda kalmadı.
• D - Bağımlılığın Tersine Çevrilmesi Prensibi (Dependency Inversion Principle): Üst seviye yönetici sınıfın, alt seviye somut sınıflara bağımlı kalmasını önlemek için kullanıldı. CihazYoneticisi, somut bir sınıf olan KonsolBildirimServisi yerine soyut bir arayüz olan IBildirimServisi üzerinden bildirim gönderir. Hangi bildirim servisinin kullanılacağı dışarıdan constructor aracılığıyla enjekte edilir.

4.HAFTA FİNAL ÖDEVİ 
1. Fonksiyonel (Kullanıcı) Amacı
•	Merkezi Kontrol: Evdeki farklı türdeki akıllı cihazları (lamba, klima, güvenlik sistemi vb.) tek bir konsol arayüzü üzerinden yönetmek.
•	Otomasyon ve Konfor: Tek bir komutla birden fazla cihazı aynı anda kontrol eden senaryolar (Evden Çıkış, Gece Modu) çalıştırarak enerji tasarrufu ve güvenlik sağlamak.
•	İzlenebilirlik (Loglama): Sistemde gerçekleşen tüm olayları ve cihaz hareketlerini zaman damgasıyla bir metin dosyasına (sistem_gecmisi.txt) kaydederek geçmişe dönük takip imkanı sunmak.

2. Projenin Temel Özellikleri
•	Dinamik Cihaz Yönetimi: Sisteme yeni lamba, klima veya güvenlik sistemi ekleme ve mevcut cihazları listeleme.
•	Durum ve Değer Kontrolü: Cihazları açıp kapatma; ayarlanabilir cihazların parlaklık (%1-100) ve sıcaklık (16°C-30°C) değerlerini güvenli sınırlar içinde değiştirme.
•	Otomasyon Senaryoları: Tek komutla birden fazla cihazı toplu halde yöneten "Evden Çıkış" ve "Gece" modlarını çalıştırma.
•	Bildirim Sistemi:
Yapılan kritik işlemleri kullanıcıya renkli konsol uyarılarıyla bildirme.
•	Kalıcı İşlem Geçmişi (Loglama): Tüm sistem hareketlerini zaman damgasıyla sistem_gecmisi.txt dosyasına kaydetme ve geçmişi program içinden okuyabilme.
3. Kullanılan OOP (Nesne Yönelimli Programlama) Kavramları
Kavram	Projedeki Karşılığı	Açıklama
Soyutlama (Abstraction)	abstract class Cihaz, IAyarlanabilir, ISenaryo	Ortak cihaz şablonu oluşturulmuş ve davranışlar arayüzlerle soyutlanmıştır.
Kalıtım (Inheritance)	Lamba : Cihaz, Klima : Cihaz, GuvenlikSistemi : Cihaz	Alt sınıflar; Kimlik, Ad, Ac() ve Kapat() gibi özellikleri Cihaz sınıfından miras alır.
Kapsülleme (Encapsulation)	_parlaklik, _hedefSicaklik, private set	Değişkenler dışarıdan doğrudan erişime kapatılmış, set bloklarıyla veri doğrulaması (1-100 arası vb.) sağlanmıştır.
Çok Biçimlilik (Polymorphism)	override BilgileriGoster(), List<Cihaz>	Farklı cihaz türleri tek bir Cihaz listesinde tutulur ve her biri kendi bilgilerini kendine özgü formatta ekrana yazdırır.

5. Kullanılan SOLID Prensipleri
•	S - Tek Sorumluluk Prensibi (Single Responsibility): Cihaz sınıfları sadece kendi durumunu bilir. Bildirim işi KonsolBildirimServisi'ne, dosya kayıt işi ise DosyaKayitServisi'ne verilmiştir.
•	O - Açık/Kapalı Prensibi (Open/Closed): Sisteme yeni bir cihaz (örneğin Akıllı Priz) veya yeni bir senaryo (örneğin Tatil Modu) eklemek istediğinizde mevcut sınıfları değiştirmenize gerek yoktur; sadece ilgili arayüzü uygulayan yeni bir sınıf yazmanız yeterlidir.
•	L - Liskov Yerine Geçme Prensibi (Liskov Substitution): Lamba, Klima ve GuvenlikSistemi sınıfları, ata sınıfları olan Cihaz yerine sorunsuzca kullanılabilir.
•	I - Arayüz Ayrımı Prensibi (Interface Segregation): Her cihaz ayarlanabilir değildir (GuvenlikSistemi gibi). Bu nedenle ayarlama yeteneği Cihaz sınıfına değil, ayrı bir IAyarlanabilir arayüzüne konulmuştur.
•	D - Bağımlılığın Tersine Çevrilmesi (Dependency Inversion): Ana program ve senaryolar doğrudan somut sınıflara değil, IBildirimServisi ve IKayitServisi arayüzlerine bağımlıdır. İleride konsol yerine SMS bildirimi veya veritabanı kaydı eklemek çok kolaydır.

1. Programın nasıl çalıştırılacağı
•	Bilgisayarınızda Visual Studio programını açın.
•	Açılış penceresinin sağ alt kısmındaki Create a new project (Yeni proje oluştur) seçeneğine tıklayın.
•	Arama kutusuna Console App yazın ve listelenen şablonlar arasından C# etiketine sahip olan Console App (Konsol Uygulaması) seçeneğini işaretleyip Next (İleri) butonuna basın.
•	Project name (Proje adı) kısmına AkilliEvSistemi yazın ve Next (İleri) deyin.
•	Framework (Çerçeve) seçim ekranında güncel olan sürümü (örneğin .NET 8.0 veya .NET 9.0) seçili bırakın ve Create (Oluştur) butonuna tıklayın.
2. Kodu Projeye Ekleme
•	Proje açıldığında ekranın ortasında otomatik olarak Program.cs dosyası görüntülenecektir. (Görünmüyorsa sağ taraftaki Solution Explorer penceresinden Program.cs dosyasına çift tıklayın).
•	Program.cs dosyasının içindeki mevcut kodların tamamını seçin (Ctrl + A) ve silin (Delete).
•	Paylaştığımız en güncel C# kodunun tamamını kopyalayıp bu boş sayfaya yapıştırın (Ctrl + V).
•	Dosyayı kaydedin (Ctrl + S).
3. Programı Çalıştırma
•	Üst araç çubuğunda yer alan yeşil oynat (Play) simgeli AkilliEvSistemi butonuna tıklayın veya klavyeden F5 (hata ayıklama ile) / Ctrl + F5 (doğrudan çalıştırma) tuşlarına basın.
•	Siyah konsol penceresi açılacak ve AKILLI EV MENÜSÜ karşınıza gelecektir. Klavyeden rakamları tuşlayıp Enter'a basarak sistemi test edebilirsiniz.
4. Kayıt Dosyasını (sistem_gecmisi.txt) Bulma
Programı çalıştırıp birkaç işlem yaptıktan sonra oluşturulan kayıt dosyasını görmek isterseniz:
•	Visual Studio'da sağ taraftaki Solution Explorer penceresinde proje adına (AkilliEvSistemi) sağ tıklayın.
•	Açılan menüden Open Folder in File Explorer (Dosya Gezgini'nde Klasörü Aç) seçeneğine tıklayın.
•	Açılan klasörde sırasıyla bin -> Debug -> net8.0 (veya seçtiğiniz .NET sürümü) klasörünün içine girin. sistem_gecmisi.txt dosyasını burada görebilirsiniz.


