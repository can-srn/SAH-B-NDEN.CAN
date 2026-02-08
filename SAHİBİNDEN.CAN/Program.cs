using System;

namespace AracOtosmasyonu
{

    enum Vites
    {
        Manuel,
        Otomatik,
        Yarı_Otomatik
    }
    enum Renk
    {
        Kırmızı,
        Beyaz,
        Siyah,
        Turuncu,
        Yeşil,
        Mavi,
        Mor,
        parliamentmavisi
    }
    enum Marka
    {
        Honda,
        Mazda,
        Ford,
        Mercedes,
        Renault,
        Toyota,
        Tofaş,
        Lamborghini,
        Ferrar,
        peugeot,
        bmw

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Otomobil arac1 = new Otomobil(Marka.peugeot, Vites.Otomatik, Renk.Siyah, "1.6 hdı", 4, "508", false, true);

            arac1.OtomabilYazdir();
            Console.WriteLine("----------------------------------------------------");
           
            Ticari ticariARAC1 = new Ticari(Marka.Mercedes, Vites.Yarı_Otomatik, Renk.Beyaz, "2",3, true, 16+1);
            ticariARAC1.Yazdir(); 


           ;
        }
    }

    class Otomobil
    {
        public Marka Marka;
        public Vites Vites;
        public Renk Renk;
        public string MotorHacmi;
        public int KapiSayisi;
        public string Model;
        public bool Ceker4;
        public bool ParkSensoru;


        public Otomobil(Marka Marka, Vites Vites, Renk Renk, string MotorHacmi, int KapiSayisi, string Model, bool Ceker4, bool ParkSensoru)// Kurucumetod çagırımı
        {
            this.Marka = Marka;  
            this.Vites = Vites;
            this.Renk = Renk;
            this.MotorHacmi = MotorHacmi;
            this.KapiSayisi = KapiSayisi;
            this.Model = Model;
            this.Ceker4 = Ceker4;
            this.ParkSensoru = ParkSensoru;
        }

        public void OtomabilYazdir()
        {
            Console.WriteLine("Exper Raporu ");
            Console.WriteLine("arac bilgileri");
            Console.WriteLine("Marka : " + this.Marka);
            Console.WriteLine("Vites  : " + this.Vites);
            Console.WriteLine("Renk  : " + this.Renk);
            Console.WriteLine("Motor Hacmi : " + this.MotorHacmi);
            Console.WriteLine("Kapı Sayısı: " + this.KapiSayisi);
            Console.WriteLine("Model : " + this.Model);
            Console.WriteLine("4x4: " + (this.Ceker4 ? "Evet" : "Hayır"));
            Console.WriteLine("Park Sensörü: " + (this.ParkSensoru ? "Var" : "Yok"));
        }
    }


    class Ticari
    {
        public Marka Marka;
        public Vites Vites;
        public Renk Renk;
        public string MotorHacmi;
        public int KapiSayisi;
        public int Kapasite;
        public bool Ceker4;
        public bool ParkSensoru;
        public int YolcuKapasite;


        public Ticari(Marka Marka, Vites Vites, Renk Renk, string MotorHacmi, int Kapasite, bool Ceker4, int yolcuKapasite)  // Kurucumetod çagırımı
        {
            this.Marka = Marka; 
            this.Vites = Vites;
            this.Renk = Renk;
            this.MotorHacmi = MotorHacmi;
            this.Kapasite = Kapasite;
            this.Ceker4 = Ceker4;
            this.YolcuKapasite = yolcuKapasite;
        }

        public void Yazdir()
        {
            Console.WriteLine("Exper Raporu ");
            Console.WriteLine("Ticari arac bigileri ");
            Console.WriteLine("Marka : " + this.Marka);
            Console.WriteLine("Vites  : " + this.Vites);
            Console.WriteLine("Renk  : " + this.Renk);
            Console.WriteLine("Motor gücü : " + this.MotorHacmi);
            Console.WriteLine("Taşıma Kapasite : " + this.Kapasite + " ton");
            Console.WriteLine("4x4: " + (this.Ceker4 ? "Evet" : "Hayır"));
            Console.WriteLine("Yolcu kapasite: " + YolcuKapasite);
        }
    }

}