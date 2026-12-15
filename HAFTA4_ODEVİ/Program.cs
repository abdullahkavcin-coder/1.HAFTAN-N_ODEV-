using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace AkilliEvSistemi
{
    public interface IAyarlanabilir
    {
        void Ayarla(int deger);
    }
    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }
    public interface IKayitServisi
    {
        void LogEkle(string islemMesaji);
        void GecmisiGoster();
    }

    // Bildirimleri ekrana yazdıran servis
    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[BİLDİRİM]: {mesaj}");
            Console.ResetColor();
        }
    }
    public class DosyaKayitServisi : IKayitServisi
    {
        private readonly string _dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu = "sistem_gecmisi.txt")
        {
            _dosyaYolu = dosyaYolu;
        }

        public void LogEkle(string islemMesaji)
        {
            try
            {
                string zamanDamgasi = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                string satir = $"[{zamanDamgasi}] {islemMesaji}{Environment.NewLine}";
                File.AppendAllText(_dosyaYolu, satir);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DOSYA HATASI] Kayıt yazılamadı: {ex.Message}");
            }
        }

        public void GecmisiGoster()
        {
            Console.WriteLine("\n=== SİSTEM İŞLEM GEÇMİŞİ ===");
            if (!File.Exists(_dosyaYolu))
            {
                Console.WriteLine("Henüz kaydedilmiş bir işlem geçmişi bulunmuyor.");
                return;
            }

            string[] satirlar = File.ReadAllLines(_dosyaYolu);
            foreach (var satir in satirlar)
            {
                Console.WriteLine(satir);
            }
        }
    }
    public interface ISenaryo
    {
        string SenaryoAdi { get; }
        void Calistir(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi);
    }

    public class EvdenCikisSenaryosu : ISenaryo
    {
        public string SenaryoAdi => "Evden Çıkış Senaryosu";

        public void Calistir(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi)
        {
            Console.WriteLine($"\n--- {SenaryoAdi} Çalıştırılıyor ---");
            foreach (var cihaz in cihazlar)
            {
                if (cihaz is Lamba || cihaz is Klima)
                {
                    cihaz.Kapat();
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    cihaz.Ac();
                }
            }
            bildirimServisi.BildirimGonder($"{SenaryoAdi} uygulandı: Tüm lambalar ve klimalar kapatıldı, güvenlik sistemi açıldı.");
        }
    }

    public class GeceSenaryosu : ISenaryo
    {
        public string SenaryoAdi => "Gece Senaryosu";

        public void Calistir(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi)
        {
            Console.WriteLine($"\n--- {SenaryoAdi} Çalıştırılıyor ---");
            foreach (var cihaz in cihazlar)
            {
                if (cihaz is Lamba || cihaz is Klima)
                {
                    cihaz.Kapat();
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    cihaz.Ac();
                }
            }
            bildirimServisi.BildirimGonder($"{SenaryoAdi} uygulandı: Tüm lambalar ve klimalar kapatıldı, güvenlik sistemi açıldı.");
        }
    }
    public abstract class Cihaz
    {
        public string Kimlik { get; }
        public string Ad { get; set; }
        public bool AcikMi { get; protected set; }

        protected Cihaz(string kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
            Console.WriteLine($"[OK] '{Ad}' ({Kimlik}) açıldı.");
        }

        public void Kapat()
        {
            AcikMi = false;
            Console.WriteLine($"[OK] '{Ad}' ({Kimlik}) kapatıldı.");
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Durum: {durum}");
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        private int _parlaklik;

        public int Parlaklik
        {
            get => _parlaklik;
            set
            {
                if (value < 1 || value > 100)
                {
                    Console.WriteLine("[HATA] Parlaklık değeri 1 ile 100 arasında olmalıdır.");
                    return;
                }
                _parlaklik = value;
            }
        }

        public Lamba(string kimlik, string ad) : base(kimlik, ad)
        {
            _parlaklik = 50;
        }

        public void Ayarla(int deger)
        {
            Parlaklik = deger;
            if (_parlaklik == deger)
            {
                Console.WriteLine($"[OK] '{Ad}' parlaklığı %{Parlaklik} olarak ayarlandı.");
            }
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        private int _hedefSicaklik;

        public int HedefSicaklik
        {
            get => _hedefSicaklik;
            set
            {
                if (value < 16 || value > 30)
                {
                    Console.WriteLine("[HATA] Hedef sıcaklık 16 ile 30 derece arasında olmalıdır.");
                    return;
                }
                _hedefSicaklik = value;
            }
        }

        public Klima(string kimlik, string ad) : base(kimlik, ad)
        {
            _hedefSicaklik = 24;
        }

        public void Ayarla(int deger)
        {
            HedefSicaklik = deger;
            if (_hedefSicaklik == deger)
            {
                Console.WriteLine($"[OK] '{Ad}' hedef sıcaklığı {HedefSicaklik}°C olarak ayarlandı.");
            }
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik}°C");
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad)
        {
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            IKayitServisi kayitServisi = new DosyaKayitServisi();
            List<Cihaz> cihazlar = new List<Cihaz>
            
            {
                new Lamba("L1", "Salon Lambası"),
                new Klima("K1", "Oturma Odası Kliması"),
                new GuvenlikSistemi("G1", "Ana Kapı Güvenliği")
            };

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV MENÜSÜ ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Ayarlanabilir Cihazı Ayarla (Lamba/Klima)");
                Console.WriteLine("6. Otomasyon Senaryosu Çalıştır");
                Console.WriteLine("7. Sistem İşlem Geçmişini Görüntüle");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine()?.Trim() ?? "";
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele(cihazlar);
                        break;
                    case "2":
                        YeniCihazEkle(cihazlar);
                        break;
                    case "3":
                        CihazDurumDegistir(cihazlar, ac: true, bildirimServisi);
                        break;
                    case "4":
                        CihazDurumDegistir(cihazlar, ac: false, bildirimServisi);
                        break;
                    case "5":
                        AyarlanabilirCihazAyarla(cihazlar, bildirimServisi);
                        break;
                    case "6":
                        SenaryoCalistir(cihazlar, bildirimServisi);
                        break;
                    case "7":
                        kayitServisi.GecmisiGoster();
                        break;
                    case "0":
                        kayitServisi.LogEkle("Sistem kapatıldı.");
                        Console.WriteLine("Çıkış yapılıyor...");
                        return;
                    default:
                        Console.WriteLine("[HATA] Geçersiz menü seçimi.");
                        break;
                }
            }
        }
        static void SenaryoCalistir(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi)
        {
            Console.WriteLine("Çalıştırmak istediğiniz senaryoyu seçin:");
            Console.WriteLine("1. Evden Çıkış Senaryosu");
            Console.WriteLine("2. Gece Senaryosu");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine()?.Trim() ?? "";

            ISenaryo? senaryo = secim switch
            {
                "1" => new EvdenCikisSenaryosu(),
                "2" => new GeceSenaryosu(),
                _ => null
            };

            if (senaryo == null)
            {
                Console.WriteLine("[HATA] Geçersiz senaryo seçimi.");
                return;
            }

            senaryo.Calistir(cihazlar, bildirimServisi);
        }

        static void CihazlariListele(List<Cihaz> cihazlar)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmuyor.");
                return;
            }

            Console.WriteLine("=== CİHAZ LİSTESİ ===");
            foreach (var cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        static void YeniCihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz Kimliği: ");
            string kimlik = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(kimlik))
            {
                Console.WriteLine("[HATA] Kimlik boş olamaz.");
                return;
            }

            if (cihazlar.Any(c => c.Kimlik.Equals(kimlik, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine($"[HATA] '{kimlik}' kimliğine sahip bir cihaz zaten mevcut.");
                return;
            }

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("[HATA] Cihaz adı boş olamaz.");
                return;
            }

            Console.WriteLine("Cihaz Türü Seçin: 1 - Lamba | 2 - Klima | 3 - Güvenlik Sistemi");
            Console.Write("Tür seçimi: ");
            string turSecim = Console.ReadLine()?.Trim() ?? "";

            Cihaz yeniCihaz = turSecim switch
            {
                "1" => new Lamba(kimlik, ad),
                "2" => new Klima(kimlik, ad),
                "3" => new GuvenlikSistemi(kimlik, ad),
                _ => null!
            };

            if (yeniCihaz == null)
            {
                Console.WriteLine("[HATA] Geçersiz cihaz türü seçildi.");
                return;
            }

            cihazlar.Add(yeniCihaz);
            Console.WriteLine($"[OK] '{ad}' başarıyla eklendi.");
        }

        static void CihazDurumDegistir(List<Cihaz> cihazlar, bool ac, IBildirimServisi bildirim)
        {
            Console.Write("İşlem yapılacak Cihaz Kimliği: ");
            string kimlik = Console.ReadLine()?.Trim() ?? "";

            Cihaz? cihaz = cihazlar.FirstOrDefault(c => c.Kimlik.Equals(kimlik, StringComparison.OrdinalIgnoreCase));
            if (cihaz == null)
            {
                Console.WriteLine($"[HATA] '{kimlik}' kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            if (ac)
            {
                cihaz.Ac();
                bildirim.BildirimGonder($"{cihaz.Ad} cihazı aktif hale getirildi.");
            }
            else
            {
                cihaz.Kapat();
                bildirim.BildirimGonder($"{cihaz.Ad} cihazı devre dışı bırakıldı.");
            }
        }

        static void AyarlanabilirCihazAyarla(List<Cihaz> cihazlar, IBildirimServisi bildirim)
        {
            Console.Write("Ayarlanacak Cihaz Kimliği: ");
            string kimlik = Console.ReadLine()?.Trim() ?? "";

            Cihaz? cihaz = cihazlar.FirstOrDefault(c => c.Kimlik.Equals(kimlik, StringComparison.OrdinalIgnoreCase));
            if (cihaz == null)
            {
                Console.WriteLine($"[HATA] '{kimlik}' kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            if (cihaz is not IAyarlanabilir ayarlanabilir)
            {
                Console.WriteLine($"[HATA] '{cihaz.Ad}' ayarlanabilir bir cihaz değildir.");
                return;
            }

            string mesaj = cihaz is Lamba
                ? "Yeni parlaklık değeri girin (1-100): "
                : "Yeni hedef sıcaklık girin (16-30): ";

            Console.Write(mesaj);
            if (!int.TryParse(Console.ReadLine(), out int deger))
            {
                Console.WriteLine("[HATA] Geçerli bir tam sayı girmelisiniz.");
                return;
            }

            ayarlanabilir.Ayarla(deger);
        }
    }
}



