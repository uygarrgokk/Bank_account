namespace BankaAtm;

/// <summary>
/// ATM makinesini modelleyen sınıf.
/// Hesapları yönetir ve kullanıcı işlemlerini koordine eder.
/// </summary>
public class Atm
{
    // Dizide tutulan örnek hesap numaraları (dizi kullanımı)
    private readonly string[] _ornekHesapNumaralari;

    // Tüm hesaplar bir List içinde tutulur
    private List<Hesap> Hesaplar { get; set; }

    public string BankaAdi { get; private set; }

    /// <summary>
    /// Constructor: ATM'yi banka adı ve örnek hesaplarla başlatır.
    /// </summary>
    public Atm(string bankaAdi)
    {
        BankaAdi = bankaAdi;
        Hesaplar = new List<Hesap>();
        _ornekHesapNumaralari = new string[] { "1001", "1002", "1003" };

        OrnekHesaplariOlustur();
    }

    /// <summary>
    /// Demo için örnek hesap nesneleri oluşturur.
    /// </summary>
    private void OrnekHesaplariOlustur()
    {
        // Nesne (object) oluşturma — her biri gerçek bir hesabı temsil eder
        Hesaplar.Add(new Hesap(_ornekHesapNumaralari[0], "Ayşe Yılmaz", "1111", 5000m));
        Hesaplar.Add(new Hesap(_ornekHesapNumaralari[1], "Mehmet Demir", "2222", 3500m));
        Hesaplar.Add(new Hesap(_ornekHesapNumaralari[2], "Zeynep Kaya", "3333", 8200m));
    }

    /// <summary>
    /// Hesap numarasına göre hesabı bulur. Bulunamazsa null döner.
    /// </summary>
    public Hesap? HesapBul(string hesapNo)
    {
        for (int i = 0; i < Hesaplar.Count; i++)
        {
            if (Hesaplar[i].HesapNo == hesapNo)
            {
                return Hesaplar[i];
            }
        }

        return null;
    }

    /// <summary>
    /// Giriş doğrulaması: hesap no + PIN kontrolü.
    /// </summary>
    public Hesap? GirisYap(string hesapNo, string pin)
    {
        Hesap? hesap = HesapBul(hesapNo);

        if (hesap == null)
        {
            return null;
        }

        if (hesap.PinDogrula(pin))
        {
            return hesap;
        }

        return null;
    }

    /// <summary>
    /// Hesap numarası listesinde aranan değerin olup olmadığını kontrol eder.
    /// Contains() metodu kullanımı.
    /// </summary>
    public bool HesapNoGecerliMi(string hesapNo)
    {
        return _ornekHesapNumaralari.Contains(hesapNo);
    }

    /// <summary>
    /// Kayıtlı tüm hesapların özet bilgisini yazdırır.
    /// </summary>
    public void TumHesaplariListele()
    {
        Console.WriteLine("\n--- Kayıtlı Hesaplar (Demo) ---");
        foreach (Hesap hesap in Hesaplar)
        {
            Console.WriteLine($"  Hesap No: {hesap.HesapNo} | Ad: {hesap.AdSoyad}");
        }
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Demo PIN'ler: 1001→1111 | 1002→2222 | 1003→3333");
    }
}
