namespace BankaAtm;

/// <summary>
/// Banka hesabını modelleyen sınıf.
/// Gerçek dünyadaki bir banka hesabının temel niteliklerini ve davranışlarını temsil eder.
/// </summary>
public class Hesap
{
    // Property (özellik) — encapsulation: dışarıdan kontrollü erişim
    public string HesapNo { get; private set; }
    public string AdSoyad { get; private set; }
    public decimal Bakiye { get; private set; }

    // PIN private tutulur; dışarıdan doğrudan okunamaz (kapsülleme)
    private string Pin { get; set; }

    // İşlem geçmişi — List kullanımı
    public List<string> IslemGecmisi { get; private set; }

    /// <summary>
    /// Constructor: hesap nesnesini başlangıç verileriyle oluşturur.
    /// </summary>
    public Hesap(string hesapNo, string adSoyad, string pin, decimal baslangicBakiye)
    {
        HesapNo = hesapNo;
        AdSoyad = adSoyad;
        Pin = pin;
        Bakiye = baslangicBakiye;
        IslemGecmisi = new List<string>();
        IslemGecmisi.Add($"Hesap oluşturuldu. Başlangıç bakiyesi: {Bakiye:C}");
    }

    /// <summary>
    /// Girilen PIN'in doğru olup olmadığını kontrol eder.
    /// </summary>
    public bool PinDogrula(string girilenPin)
    {
        return Pin == girilenPin;
    }

    /// <summary>
    /// Hesaba para yatırır. Başarılıysa true döner.
    /// </summary>
    public bool ParaYatir(decimal miktar)
    {
        if (miktar <= 0)
        {
            return false;
        }

        Bakiye += miktar;
        IslemGecmisi.Add($"Para yatırma: +{miktar:C} | Yeni bakiye: {Bakiye:C}");
        return true;
    }

    /// <summary>
    /// Hesaptan para çeker. Yetersiz bakiye veya geçersiz miktarda false döner.
    /// </summary>
    public bool ParaCek(decimal miktar)
    {
        if (miktar <= 0 || miktar > Bakiye)
        {
            return false;
        }

        Bakiye -= miktar;
        IslemGecmisi.Add($"Para çekme: -{miktar:C} | Yeni bakiye: {Bakiye:C}");
        return true;
    }

    /// <summary>
    /// Başka bir hesaba para transfer eder.
    /// </summary>
    public bool TransferYap(Hesap hedefHesap, decimal miktar)
    {
        if (miktar <= 0 || miktar > Bakiye)
        {
            return false;
        }

        Bakiye -= miktar;
        hedefHesap.Bakiye += miktar;

        IslemGecmisi.Add(
            $"Transfer gönderildi: -{miktar:C} → {hedefHesap.HesapNo} | Yeni bakiye: {Bakiye:C}");
        hedefHesap.IslemGecmisi.Add(
            $"Transfer alındı: +{miktar:C} ← {HesapNo} | Yeni bakiye: {hedefHesap.Bakiye:C}");

        return true;
    }

    /// <summary>
    /// Hesap bilgilerini okunabilir metin olarak döndürür.
    /// </summary>
    public string BilgiGetir()
    {
        return $"Hesap No: {HesapNo} | Ad Soyad: {AdSoyad} | Bakiye: {Bakiye:C}";
    }
}
