namespace BankaAtm;

/// <summary>
/// Banka ATM Uygulaması — Başlangıç Seviyesi
/// Kazanımlar: değişkenler, karar yapıları, döngüler, diziler, listeler,
/// sınıf/nesne, property, metot, constructor, encapsulation.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        // Atm nesnesi oluşturma (constructor ile başlangıç verisi)
        Atm atm = new Atm("Ninova Bank");

        Console.WriteLine("=================================");
        Console.WriteLine($"   {atm.BankaAdi} ATM'ye Hoş Geldiniz");
        Console.WriteLine("=================================");

        atm.TumHesaplariListele();

        // Giriş denemesi — en fazla 3 hak
        Hesap? aktifHesap = null;
        int denemeHakki = 3;

        while (denemeHakki > 0 && aktifHesap == null)
        {
            Console.Write("\nHesap numaranızı girin: ");
            string? hesapNoGiris = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(hesapNoGiris))
            {
                Console.WriteLine("Hesap numarası boş olamaz.");
                denemeHakki--;
                continue;
            }

            // ToLower() — kullanıcı büyük/küçük harf karışık yazsa da temizle
            string hesapNo = hesapNoGiris.Trim().ToLower();

            // Contains() — geçerli hesap numarası mı?
            if (!atm.HesapNoGecerliMi(hesapNo))
            {
                Console.WriteLine("Bu hesap numarası sistemde bulunamadı.");
                denemeHakki--;
                Console.WriteLine($"Kalan deneme hakkı: {denemeHakki}");
                continue;
            }

            Console.Write("PIN kodunuzu girin: ");
            string? pinGiris = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(pinGiris))
            {
                Console.WriteLine("PIN boş olamaz.");
                denemeHakki--;
                continue;
            }

            aktifHesap = atm.GirisYap(hesapNo, pinGiris.Trim());

            if (aktifHesap == null)
            {
                denemeHakki--;
                Console.WriteLine($"Hatalı PIN! Kalan deneme hakkı: {denemeHakki}");
            }
        }

        if (aktifHesap == null)
        {
            Console.WriteLine("\n3 hatalı deneme. Kartınız bloke edildi. Güle güle!");
            return;
        }

        Console.WriteLine($"\nHoş geldiniz, {aktifHesap.AdSoyad}!");

        // Ana menü döngüsü
        bool cikisYapildi = false;

        while (!cikisYapildi)
        {
            MenuyuGoster();

            Console.Write("Seçiminiz: ");
            string? secimGiris = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(secimGiris))
            {
                Console.WriteLine("Geçersiz seçim. Lütfen tekrar deneyin.");
                continue;
            }

            // int.Parse — metin olarak alınan seçimi sayıya çevir
            int secim;
            try
            {
                secim = int.Parse(secimGiris.Trim());
            }
            catch (FormatException)
            {
                Console.WriteLine("Lütfen sayısal bir değer girin.");
                continue;
            }

            // Karar yapısı (switch)
            switch (secim)
            {
                case 1:
                    BakiyeGoster(aktifHesap);
                    break;
                case 2:
                    ParaYatirIslemi(aktifHesap);
                    break;
                case 3:
                    ParaCekIslemi(aktifHesap);
                    break;
                case 4:
                    TransferIslemi(atm, aktifHesap);
                    break;
                case 5:
                    IslemGecmisiGoster(aktifHesap);
                    break;
                case 6:
                    Console.WriteLine($"\nTeşekkürler, {aktifHesap.AdSoyad}. İyi günler!");
                    cikisYapildi = true;
                    break;
                default:
                    Console.WriteLine("Geçersiz menü seçimi. 1-6 arası bir sayı girin.");
                    break;
            }
        }
    }

    /// <summary>
    /// Ana menüyü ekrana yazdırır.
    /// </summary>
    static void MenuyuGoster()
    {
        Console.WriteLine("\n========== ATM MENÜ ==========");
        Console.WriteLine("1. Bakiye Sorgula");
        Console.WriteLine("2. Para Yatır");
        Console.WriteLine("3. Para Çek");
        Console.WriteLine("4. Para Transferi");
        Console.WriteLine("5. İşlem Geçmişi");
        Console.WriteLine("6. Çıkış");
        Console.WriteLine("==============================");
    }

    /// <summary>
    /// Bakiyeyi gösterir — parametreli metot.
    /// </summary>
    static void BakiyeGoster(Hesap hesap)
    {
        Console.WriteLine($"\nGüncel bakiyeniz: {hesap.Bakiye:C}");
    }

    /// <summary>
    /// Para yatırma işlemini yönetir.
    /// </summary>
    static void ParaYatirIslemi(Hesap hesap)
    {
        Console.Write("Yatırmak istediğiniz tutarı girin: ");
        string? tutarGiris = Console.ReadLine();

        decimal tutar = TutarOku(tutarGiris);
        if (tutar < 0)
        {
            Console.WriteLine("Geçersiz tutar girdiniz.");
            return;
        }

        bool basarili = hesap.ParaYatir(tutar);

        if (basarili)
        {
            Console.WriteLine($"İşlem başarılı. Yeni bakiye: {hesap.Bakiye:C}");
        }
        else
        {
            Console.WriteLine("Para yatırılamadı. Tutar 0'dan büyük olmalıdır.");
        }
    }

    /// <summary>
    /// Para çekme işlemini yönetir.
    /// </summary>
    static void ParaCekIslemi(Hesap hesap)
    {
        Console.Write("Çekmek istediğiniz tutarı girin: ");
        string? tutarGiris = Console.ReadLine();

        decimal tutar = TutarOku(tutarGiris);
        if (tutar < 0)
        {
            Console.WriteLine("Geçersiz tutar girdiniz.");
            return;
        }

        bool basarili = hesap.ParaCek(tutar);

        if (basarili)
        {
            Console.WriteLine($"İşlem başarılı. Yeni bakiye: {hesap.Bakiye:C}");
        }
        else
        {
            Console.WriteLine("Para çekilemedi. Yetersiz bakiye veya geçersiz tutar.");
        }
    }

    /// <summary>
    /// Başka bir hesaba transfer işlemini yönetir.
    /// </summary>
    static void TransferIslemi(Atm atm, Hesap gonderen)
    {
        Console.Write("Alıcı hesap numarasını girin: ");
        string? hedefNoGiris = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(hedefNoGiris))
        {
            Console.WriteLine("Hesap numarası boş olamaz.");
            return;
        }

        string hedefNo = hedefNoGiris.Trim().ToLower();

        if (hedefNo == gonderen.HesapNo)
        {
            Console.WriteLine("Kendi hesabınıza transfer yapamazsınız.");
            return;
        }

        Hesap? alici = atm.HesapBul(hedefNo);

        if (alici == null)
        {
            Console.WriteLine("Alıcı hesap bulunamadı.");
            return;
        }

        Console.Write($"Transfer tutarını girin (Alıcı: {alici.AdSoyad}): ");
        string? tutarGiris = Console.ReadLine();

        decimal tutar = TutarOku(tutarGiris);
        if (tutar < 0)
        {
            Console.WriteLine("Geçersiz tutar girdiniz.");
            return;
        }

        bool basarili = gonderen.TransferYap(alici, tutar);

        if (basarili)
        {
            Console.WriteLine($"Transfer başarılı. Yeni bakiyeniz: {gonderen.Bakiye:C}");
        }
        else
        {
            Console.WriteLine("Transfer başarısız. Yetersiz bakiye veya geçersiz tutar.");
        }
    }

    /// <summary>
    /// İşlem geçmişini listeler — List ve foreach kullanımı.
    /// </summary>
    static void IslemGecmisiGoster(Hesap hesap)
    {
        Console.WriteLine("\n--- İşlem Geçmişi ---");

        if (hesap.IslemGecmisi.Count == 0)
        {
            Console.WriteLine("Henüz işlem yok.");
            return;
        }

        for (int i = 0; i < hesap.IslemGecmisi.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {hesap.IslemGecmisi[i]}");
        }
    }

    /// <summary>
    /// Kullanıcıdan gelen tutar metnini decimal'e çevirir.
    /// Hatalı girişte -1 döner (dönüş değerli metot).
    /// </summary>
    static decimal TutarOku(string? giris)
    {
        if (string.IsNullOrWhiteSpace(giris))
        {
            return -1;
        }

        try
        {
            return decimal.Parse(giris.Trim());
        }
        catch (FormatException)
        {
            return -1;
        }
    }
}
