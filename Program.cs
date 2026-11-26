using System.Text;

namespace ManavApp;

// Hafta 7: Delege Tanımı
public delegate void ManavBildirimi(string mesaj);

internal class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Hafta 6: Generic Liste (List<T>)
        List<ManavUrunu> sepet = new List<ManavUrunu>
        {
            new YerliUrun("Elma", UrunTuru.Meyve, 40, 2),
            new YerliUrun("Domates", UrunTuru.Sebze, 35, 3),
            new IthalUrun("Avokado", UrunTuru.Meyve, 90, 1)
        };

        // Hafta 7: Lambda ile delegeye metot bağlama
        ManavBildirimi bildir = mesaj => Console.WriteLine("[MANAV] " + mesaj);

        while (true)
        {
            Console.WriteLine($"\n=== MANAV APP (Ürün Sayısı: {ManavUrunu.ToplamUrun}) ===");
            Console.WriteLine("1. Ürünleri Listele");
            Console.WriteLine("2. Yeni Ürün Ekle");
            Console.WriteLine("3. Sadece Meyveleri Göster (LINQ)");
            Console.WriteLine("0. Çıkış");
            Console.Write("Seçim: ");

            string? secim = Console.ReadLine();

            if (secim == "1")
            {
                foreach (ManavUrunu u in sepet)
                    Console.WriteLine(" - " + u.BilgiVer());
            }
            else if (secim == "2")
            {
                // Hafta 7: try-catch ile hata yakalama
                try
                {
                    Console.Write("Ürün Adı: ");
                    string ad = Console.ReadLine() ?? "Ürün";

                    Console.Write("Tür (1:Meyve, 2:Sebze): ");
                    UrunTuru tur = Console.ReadLine() == "2" ? UrunTuru.Sebze : UrunTuru.Meyve;

                    Console.Write("Kg Fiyatı (TL): ");
                    double fiyat = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Kaç Kilo: ");
                    double kilo = Convert.ToDouble(Console.ReadLine());

                    Console.Write("İthal mi? (e/h): ");
                    ManavUrunu yeni = Console.ReadLine() == "e"
                        ? new IthalUrun(ad, tur, fiyat, kilo)
                        : new YerliUrun(ad, tur, fiyat, kilo);

                    sepet.Add(yeni);
                    bildir(yeni.Ad + " sepete eklendi.");
                }
                catch (MiktarHatasi ex)
                {
                    Console.WriteLine("Özel Hata: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Hata: " + ex.Message);
                }
            }
            else if (secim == "3")
            {
                // Hafta 6: LINQ (Where + OrderBy)
                var meyveler = sepet
                    .Where(u => u.Tur == UrunTuru.Meyve)
                    .OrderBy(u => u.ToplamTutar());

                foreach (ManavUrunu m in meyveler)
                    Console.WriteLine(" * " + m.BilgiVer());
            }
            else if (secim == "0")
            {
                break;
            }
        }
    }
}
