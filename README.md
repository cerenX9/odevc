# Kısa Manav Uygulaması (`ManavApp`)

Hafta 4, 5, 6 ve 7 C# ders konularını kapsayan **yalnızca 2 kod dosyalık** sade bir .NET 9 konsol uygulamasıdır.

## Proje Dosyaları

- [ManavModelleri.cs](ManavModelleri.cs) — Veri modelleri, enum, arayüz, kalıtım ve özel hata sınıfı
- [Program.cs](Program.cs) — Liste, LINQ filtreleme, delege/lambda, hata yakalama ve konsol menüsü

---

## Kullanılan C# Kalıpları ve Açıklamaları

### Hafta 4 — OOP Temelleri (`ManavModelleri.cs`)

1. **`enum` (Sabit Seçenek Listesi)**
   ```csharp
   public enum UrunTuru { Meyve, Sebze }
   ```
   Yazım hatası yapmadan yalnızca `Meyve` veya `Sebze` değerlerinin kullanılmasını sağlar.

2. **Kapsülleme (`private` alan + `get`/`set` Property)**
   ```csharp
   private double _kilo;
   public double Kilo
   {
       get { return _kilo; }
       set
       {
           if (value <= 0) throw new MiktarHatasi("Kilo 0'dan büyük olmalıdır!");
           _kilo = value;
       }
   }
   ```
   `_kilo` alanını dışarıya kapatır; değer atanırken `0` veya negatif kontrolü yapar.

3. **Auto-Property & `{ get; private set; }`**
   ```csharp
   public static int ToplamUrun { get; private set; }
   ```
   Dışarıdan okunabilir, ancak yalnızca sınıf içinden değiştirilebilir.

4. **`static` Üye**
   `ToplamUrun` nesneye değil `ManavUrunu` sınıfına aittir; `ManavUrunu.ToplamUrun` şeklinde nesne üretmeden okunur ve her yeni üründe 1 artar.

5. **Constructor (`Yapıcı Metot`) ve `this`**
   `public ManavUrunu(...)` nesne `new` ile oluşturulurken ilk değerleri atar; `this.Ad = ad;` ile sınıf üyesi ve parametre adı karışmaz.

---

### Hafta 5 — Kalıtım ve Polimorfizm (`ManavModelleri.cs`)

6. **`abstract class` ve `abstract` Metot**
   `public abstract class ManavUrunu` doğrudan `new ManavUrunu(...)` ile üretilemeyen şablon sınıftır. İçindeki `public abstract double ToplamTutar();` metodunun gövdesi yoktur; alt sınıflar bu metodu yazmak zorundadır.

7. **Kalıtım (`:`) ve `base(...)`**
   `public class YerliUrun : ManavUrunu` ve `public class IthalUrun : ManavUrunu` üst sınıfın özelliklerini miras alır; `: base(ad, tur, kgFiyat, kilo)` ile üst sınıfın yapıcı metodunu çağırır.

8. **Polimorfizm (`override`)**
   - `YerliUrun`: `public override double ToplamTutar() => Kilo * KgFiyat;`
   - `IthalUrun`: `public override double ToplamTutar() => (Kilo * KgFiyat) + 20;`
   Aynı `List<ManavUrunu>` içindeki her ürün `u.BilgiVer()` çağrıldığında kendi türünün `ToplamTutar()` hesabını çalıştırır.

---

### Hafta 6 — Arayüzler, Koleksiyonlar ve LINQ (`ManavModelleri.cs` & `Program.cs`)

9. **`interface` (Arayüz)**
   `public interface IYaziylaBilgi { string BilgiVer(); }`
   `ManavUrunu` bu arayüzü uyguladığı için `BilgiVer()` metodunu sağlamak zorundadır.

10. **Generic Koleksiyon (`List<T>`)**
    `List<ManavUrunu> sepet = new List<ManavUrunu> { ... };`
    Tip güvenli, dinamik boyutlu ürün listesi tutar.

11. **LINQ (`Where` + `OrderBy`)**
    ```csharp
    var meyveler = sepet
        .Where(u => u.Tur == UrunTuru.Meyve)
        .OrderBy(u => u.ToplamTutar());
    ```
    `Where` sadece meyveleri filtreler, `OrderBy` toplam tutara göre küçükten büyüğe sıralar.

---

### Hafta 7 — Hata Yönetimi ve Delegeler (`ManavModelleri.cs` & `Program.cs`)

12. **Özel Hata Sınıfı (`Custom Exception`) & `throw`**
    `public class MiktarHatasi : Exception` kendi hata sınıfımızdır; `Kilo <= 0` olduğunda `throw new MiktarHatasi(...)` ile fırlatılır.

13. **Çoklu `try-catch`**
    `catch (MiktarHatasi ex)` en üstte (özel hata), `catch (Exception ex)` altta (genel hatalar) yer alır; hatalı girişte program çökmeden uyarı verir.

14. **`delegate` ve Lambda (`=>`)**
    ```csharp
    public delegate void ManavBildirimi(string mesaj);
    ManavBildirimi bildir = mesaj => Console.WriteLine("[MANAV] " + mesaj);
    ```
    Delege metot referansı tutar; `=>` lambda ifadesiyle kısa bildirim fonksiyonu bağlanır ve ürün eklenince çağrılır.

---

## Çalıştırma

Masaüstündeki **ManavApp** kısayolundan Visual Studio 2022 ile açıp **F5**'e basabilir veya terminalden çalıştırabilirsin:

```powershell
cd ManavApp
dotnet run
```
