namespace ManavApp;

// Hafta 4: Enum
public enum UrunTuru { Meyve, Sebze }

// Hafta 6: Interface
public interface IYaziylaBilgi
{
    string BilgiVer();
}

// Hafta 7: Özel Hata Sınıfı
public class MiktarHatasi : Exception
{
    public MiktarHatasi(string mesaj) : base(mesaj) { }
}

// Hafta 5: Abstract Temel Sınıf
public abstract class ManavUrunu : IYaziylaBilgi
{
    public static int ToplamUrun { get; private set; }
    private double _kilo;

    public string Ad { get; set; }
    public UrunTuru Tur { get; set; }
    public double KgFiyat { get; set; }

    // Hafta 4: Kapsülleme (private alan + property kontrolü)
    public double Kilo
    {
        get { return _kilo; }
        set
        {
            if (value <= 0) throw new MiktarHatasi("Kilo 0'dan büyük olmalıdır!");
            _kilo = value;
        }
    }

    public ManavUrunu(string ad, UrunTuru tur, double kgFiyat, double kilo)
    {
        this.Ad = ad;
        this.Tur = tur;
        this.KgFiyat = kgFiyat;
        this.Kilo = kilo;
        ToplamUrun++;
    }

    public abstract double ToplamTutar();

    public string BilgiVer()
    {
        return $"{Ad} ({Tur}) - {Kilo} kg x {KgFiyat} TL = {ToplamTutar()} TL";
    }
}

// Hafta 5: Kalıtım + Polimorfizm (override)
public class YerliUrun : ManavUrunu
{
    public YerliUrun(string ad, UrunTuru tur, double kgFiyat, double kilo)
        : base(ad, tur, kgFiyat, kilo) { }

    public override double ToplamTutar() => Kilo * KgFiyat;
}

public class IthalUrun : ManavUrunu
{
    public IthalUrun(string ad, UrunTuru tur, double kgFiyat, double kilo)
        : base(ad, tur, kgFiyat, kilo) { }

    // İthal ürünlerde +20 TL gümrük farkı
    public override double ToplamTutar() => (Kilo * KgFiyat) + 20;
}
