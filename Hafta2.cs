using System;
using System.Collections.Generic;

namespace AkilliEvProjesi
{
    interface IAyarlanabilir
    {
        void DegerAyarla(int yeniDeger);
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

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>();
            cihazlar.Add(new Lamba(1, "Salon Lambası"));
            cihazlar.Add(new Klima(2, "Yatak Odası Kliması"));
            cihazlar.Add(new GuvenlikSistemi(3, "Giriş Güvenlik Sistemi"));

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
                    Console.WriteLine("\n--- Cihaz Listesi ---");
                    foreach (Cihaz c in cihazlar)
                    {
                        c.BilgileriGoster();
                    }
                }
                else if (secim == "2")
                {
                    Console.Write("Cihaz Kimliği (ID): ");
                    int yeniKimlik = int.Parse(Console.ReadLine());

                    bool ayniIdVarMi = false;
                    foreach (Cihaz c in cihazlar)
                    {
                        if (c.Kimlik == yeniKimlik)
                        {
                            ayniIdVarMi = true;
                            break;
                        }
                    }

                    if (ayniIdVarMi)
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

                        cihazlar.Add(yeniCihaz);
                        Console.WriteLine($"{yeniAd} başarıyla eklendi.");
                    }
                }
                else if (secim == "3")
                {
                    Console.Write("Açılacak cihazın kimliği: ");
                    int id = int.Parse(Console.ReadLine());

                    Cihaz bulunan = CihazBul(cihazlar, id);
                    if (bulunan == null)
                    {
                        Console.WriteLine($"Hata: {id} kimliğine sahip bir cihaz bulunamadı!");
                    }
                    else
                    {
                        bulunan.Ac();
                        Console.WriteLine($"{bulunan.Ad} açıldı.");
                    }
                }
                else if (secim == "4")
                {
                    Console.Write("Kapatılacak cihazın kimliği: ");
                    int id = int.Parse(Console.ReadLine());

                    Cihaz bulunan = CihazBul(cihazlar, id);
                    if (bulunan == null)
                    {
                        Console.WriteLine($"Hata: {id} kimliğine sahip bir cihaz bulunamadı!");
                    }
                    else
                    {
                        bulunan.Kapat();
                        Console.WriteLine($"{bulunan.Ad} kapatıldı.");
                    }
                }
                else if (secim == "5")
                {
                    Console.Write("Ayarlanacak cihazın kimliği: ");
                    int id = int.Parse(Console.ReadLine());

                    Cihaz bulunan = CihazBul(cihazlar, id);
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
                        if (bulunan is Lamba)
                        {
                            Console.Write("Yeni parlaklık değerini girin (1-100): ");
                        }
                        else if (bulunan is Klima)
                        {
                            Console.Write("Yeni hedef sıcaklık değerini girin (16-30): ");
                        }

                        int yeniDeger = int.Parse(Console.ReadLine());
                        ayarlanabilirCihaz.DegerAyarla(yeniDeger);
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

        static Cihaz CihazBul(List<Cihaz> liste, int id)
        {
            foreach (Cihaz c in liste)
            {
                if (c.Kimlik == id)
                {
                    return c;
                }
            }
            return null;
        }
    }
}
