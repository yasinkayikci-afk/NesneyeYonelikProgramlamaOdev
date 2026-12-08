using System;
using System.Collections.Generic;

namespace AkilliEvProjesi
{
    interface IAyarlanabilir
    {
        void DegerAyarla(int yeniDeger);
    }

    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; set; }

        public Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.Write($"Kimlik: {Kimlik} | Ad: {Ad} | Durum: {durum}");
        }
    }

    class Lamba : Cihaz, IAyarlanabilir
    {
        private int _parlaklik;
        public int Parlaklik
        {
            get { return _parlaklik; }
            set
            {
                if (value >= 1 && value < 100)
                {
                    _parlaklik = value;
                }
                else
                {
                    Console.WriteLine("Hata:Parlaklık 1-100 arasında olmalıdır.");
                }
            }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50;
        }

        public void DegerAyarla(int yeniDeger)
        {
            Parlaklik = yeniDeger;
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine($"Tür: Lamba , Parlaklık: %{Parlaklik}");
        }
    }

    class Klima : Cihaz, IAyarlanabilir
    {
        private int _sicaklik;
        public int Sicaklik
        {
            get { return _sicaklik; }
            set
            {
                if (value >= 16 && value <= 30)
                {
                    _sicaklik = value;
                }
                else
                {
                    Console.WriteLine("Hata: Sıcaklık 16-30 °C arasında olmalıdır.");
                }
            }
        }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            Sicaklik = 25;
        }

        public void DegerAyarla(int yeniDeger)
        {
            Sicaklik = yeniDeger;
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine($"Tür: Klima , Hedef Sıcaklık: {Sicaklik} °C");
        }
    }

    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine("Tür: Güvenlik Sistemi");
        }
    }

    class CihazYoneticisi
    {
        private List<Cihaz> cihazlar;
        private IBildirimServisi bildirimServisi;

        public CihazYoneticisi(IBildirimServisi servis)
        {
            cihazlar = new List<Cihaz>();
            bildirimServisi = servis;
        }

        public Cihaz CihazBul(int id)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c.Kimlik == id)
                {
                    return c;
                }
            }
            return null;
        }

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (CihazBul(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine($"Hata: {yeniCihaz.Kimlik} kimliğine sahip bir cihaz zaten var!");
                return;
            }

            cihazlar.Add(yeniCihaz);
            bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} eklendi.");
        }

        public void CihazlariListele()
        {
            Console.WriteLine("\n--- Cihaz Listesi ---");
            foreach (Cihaz c in cihazlar)
            {
                c.BilgileriGoster();
            }
        }

        public void CihazAc(int id)
        {
            Cihaz bulunan = CihazBul(id);
            if (bulunan == null)
            {
                Console.WriteLine($"Hata: {id} kimliğine sahip bir cihaz bulunamadı!");
            }
            else
            {
                bulunan.Ac();
                bildirimServisi.BildirimGonder($"{bulunan.Ad} acildi.");
            }
        }

        public void CihazKapat(int id)
        {
            Cihaz bulunan = CihazBul(id);
            if (bulunan == null)
            {
                Console.WriteLine($"Hata: {id} kimliğine sahip bir cihaz bulunamadı!");
            }
            else
            {
                bulunan.Kapat();
                bildirimServisi.BildirimGonder($"{bulunan.Ad} kapatildi.");
            }
        }

        public void CihazAyarla(int id, int yeniDeger)
        {
            Cihaz bulunan = CihazBul(id);
            if (bulunan == null)
            {
                Console.WriteLine($"Hata: {id} kimliğine sahip bir cihaz bulunamadı!");
            }
            else if (!(bulunan is IAyarlanabilir ayarlanabilirCihaz))
            {
                Console.WriteLine($"Hata: {bulunan.Ad} ayarlanabilir bir cihaz değildir!");
            }
            else if (!bulunan.AcikMi)
            {
                Console.WriteLine($"Hata: {bulunan.Ad} kapalı durumda! Ayar yapabilmek için önce cihazı açmalısınız.");
            }
            else
            {
                ayarlanabilirCihaz.DegerAyarla(yeniDeger);

                if (bulunan is Lamba lamba)
                {
                    bildirimServisi.BildirimGonder($"{lamba.Ad} parlaklığı %{lamba.Parlaklik} olarak ayarlandi.");
                }
                else if (bulunan is Klima klima)
                {
                    bildirimServisi.BildirimGonder($"{klima.Ad} {klima.Sicaklik} dereceye ayarlandi.");
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            yonetici.CihazEkle(new Lamba(1, "Salon Lambası"));
            yonetici.CihazEkle(new Klima(2, "Yatak Odası Kliması"));
            yonetici.CihazEkle(new GuvenlikSistemi(3, "Giriş Güvenlik Sistemi"));

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV SİSTEMİ ---");
                Console.WriteLine("1- Cihazları Listele");
                Console.WriteLine("2- Yeni Cihaz Ekle");
                Console.WriteLine("3- Cihaz Aç");
                Console.WriteLine("4- Cihaz Kapat");
                Console.WriteLine("5- Cihaz Ayarla");
                Console.WriteLine("6- Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    yonetici.CihazlariListele();
                }
                else if (secim == "2")
                {
                    Console.Write("Cihaz Kimliği (ID): ");
                    int yeniKimlik = int.Parse(Console.ReadLine());

                    if (yonetici.CihazBul(yeniKimlik) != null)
                    {
                        Console.WriteLine($"Hata: {yeniKimlik} kimliğine sahip bir cihaz zaten var!");
                    }
                    else
                    {
                        Console.Write("Cihaz Adı: ");
                        string yeniAd = Console.ReadLine();

                        Console.Write("Cihaz Türü Seçin (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
                        int turSecim = int.Parse(Console.ReadLine());

                        Cihaz yeniCihaz = null;
                        if (turSecim == 1)
                        {
                            yeniCihaz = new Lamba(yeniKimlik, yeniAd);
                        }
                        else if (turSecim == 2)
                        {
                            yeniCihaz = new Klima(yeniKimlik, yeniAd);
                        }
                        else if (turSecim == 3)
                        {
                            yeniCihaz = new GuvenlikSistemi(yeniKimlik, yeniAd);
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz tür girdiniz ");
                        }

                        yonetici.CihazEkle(yeniCihaz);
                    }
                }
                else if (secim == "3")
                {
                    Console.Write("Açılacak cihazın kimliği: ");
                    int id = int.Parse(Console.ReadLine());
                    yonetici.CihazAc(id);
                }
                else if (secim == "4")
                {
                    Console.Write("Kapatılacak cihazın kimliği: ");
                    int id = int.Parse(Console.ReadLine());
                    yonetici.CihazKapat(id);
                }
                else if (secim == "5")
                {
                    Console.Write("Ayarlanacak cihazın kimliği: ");
                    int id = int.Parse(Console.ReadLine());

                    Cihaz bulunan = yonetici.CihazBul(id);
                    if (bulunan == null)
                    {
                        Console.WriteLine($"Hata: {id} kimliğine sahip bir cihaz bulunamadı!");
                    }
                    else if (!(bulunan is IAyarlanabilir))
                    {
                        Console.WriteLine($"Hata: {bulunan.Ad} ayarlanabilir bir cihaz değildir!");
                    }
                    else if (!bulunan.AcikMi)
                    {
                        Console.WriteLine($"Hata: {bulunan.Ad} kapalı durumda! Ayar yapabilmek için önce cihazı açmalısınız.");
                    }
                    else
                    {
                        if (bulunan is Lamba)
                        {
                            Console.Write("Yeni parlaklık değerini girin (1-100): ");
                        }
                        else if (bulunan is Klima)
                        {
                            Console.Write("Yeni hedef sıcaklık değerini girin (16-30): ");
                        }

                        int yeniDeger = int.Parse(Console.ReadLine());
                        yonetici.CihazAyarla(id, yeniDeger);
                    }
                }
                else if (secim == "6")
                {
                    Console.WriteLine("Çıkış yapılıyor...");
                    break;
                }
                else
                {
                    Console.WriteLine("Hatalı seçim yaptınız, tekrar deneyin.");
                }
            }
        }
    }
}
