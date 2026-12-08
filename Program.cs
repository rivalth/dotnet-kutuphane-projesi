string BosOlmayanaKadarOku(string soru)
{
    Console.Write(soru);
    string? cikti = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(cikti))
    {
        Console.Write("Boş bırakamazsın, tekrar dene: ");
        cikti = Console.ReadLine();
    }
    return cikti;
}

string? girdi = "";
Kutuphane kutuphane = new Kutuphane();
while (girdi != "0")
{
    Console.WriteLine("1) Kitap Ekle");
    Console.WriteLine("2) Üye Ekle");
    Console.WriteLine("3) Ödünç Ver");
    Console.WriteLine("4) İade Al");
    Console.WriteLine("5) Listele");
    Console.WriteLine("0) Çıkış");

    Console.Write("Bir menü numarası yazınız: ");
    girdi = Console.ReadLine();
    try
    {
        switch (girdi)
        {
            case "0":
                break;
            case "1":
                {
                    string kitapAdi = BosOlmayanaKadarOku("Oluşturmak istediğiniz kitabın Adını yazınız: ");
                    string kitapYazari = BosOlmayanaKadarOku($"{kitapAdi} Kitabın yazarı kim?: ");

                    kutuphane.KitapEkle(kitapAdi, kitapYazari);
                    break;
                }

            case "2":
                {
                    // Üye oluştur
                    string uyeAdi = BosOlmayanaKadarOku("Oluşturmak istediğiniz üyenin Adını yazınız: ");

                    kutuphane.UyeEkle(uyeAdi);
                    break;
                }
            case "3":
                {
                    // Ödünç ver
                    string kitapAdi = BosOlmayanaKadarOku("Verilecek kitabın adını giriniz: ");
                    string uyeAdi = BosOlmayanaKadarOku($"{kitapAdi} kitabının verileceği üyenin adını yazınız: ");

                    kutuphane.OduncVer(uyeAdi, kitapAdi);
                    break;
                }
            case "4":
                {
                    // İade al
                    string kitapAdi = BosOlmayanaKadarOku("İade alınacak kitabın adını giriniz: ");
                    string uyeAdi = BosOlmayanaKadarOku("Kitabın iadesinin alınacağı üyenin adını giriniz: ");

                    kutuphane.IadeAl(uyeAdi, kitapAdi);
                    break;
                }
            case "5":
                // Kitapları Listele
                Console.WriteLine("Kütüphanemizdeki Kitapların Listesi:");
                kutuphane.KitapListele();
                Console.WriteLine("-----------------------");
                break;
            default:
                // Hatalı giriş
                Console.WriteLine("Hatalı giriş yapıldı, lütfen bir menü numarası giriniz..");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}
Console.WriteLine("Çıkış yapıldı..");
class Kitap
{
    public string Ad { get; set; }
    public string Yazar { get; set; }
    public bool OduncteMi => this.OduncTarihi is not null;
    public DateTime? OduncTarihi { get; private set; }
    public Kitap(string ad, string yazar) { this.Ad = ad; this.Yazar = yazar; }

    public void OduncAlindi()
    {
        OduncTarihi = DateTime.Today;
    }
    public void IadeAlindi()
    {
        OduncTarihi = null;
    }
}

class Uye
{
    public string Ad { get; set; }
    public List<Kitap> Kitaplar = new List<Kitap>();
    public Uye(string ad) { this.Ad = ad; }
}

class Kutuphane
{
    private List<Kitap> Kitaplar = new List<Kitap>();
    private List<Uye> Uyeler = new List<Uye>();


    private Uye UyeBul(string uyeAdi)
    {
        Uye? uye = null;
        foreach (var _uye in Uyeler)
        {
            if (_uye.Ad == uyeAdi)
            {
                uye = _uye;
                break;
            }
        }
        if (uye is null)
            throw new ArgumentException("Aradığınız üye bulunamadı..");

        return uye;
    }
    private Kitap KitapBul(string kitapAdi)
    {
        Kitap? kitap = null;
        foreach (var _kitap in Kitaplar)
        {
            if (_kitap.Ad == kitapAdi)
            {
                kitap = _kitap;
                break;
            }
        }
        if (kitap is null)
            throw new ArgumentException("Aradığınız kitap bulunamadı..");

        return kitap;
    }
    public void KitapEkle(string ad, string yazar)
    {
        var kitap = new Kitap(ad, yazar);
        Kitaplar.Add(kitap);

        Console.WriteLine($"{ad} Kitabı oluşturuldu, yazarı: {yazar}.");
    }
    public void UyeEkle(string ad)
    {
        var uye = new Uye(ad);
        Uyeler.Add(uye);
        Console.WriteLine($"{ad} Üyesi oluşturuldu.");
    }

    public void OduncVer(string uyeAd, string kitapAd)
    {
        // üyeyi bul, yoksa hata
        Uye uye = UyeBul(uyeAd);

        // kitabı bul, yoksa hata
        Kitap kitap = KitapBul(kitapAd);

        if (kitap.OduncteMi)
        {
            if (uye.Kitaplar.Contains(kitap))
                throw new InvalidOperationException($"Kitap zaten {uyeAd} tarafından ödünç alınmış.");

            throw new InvalidOperationException("Bu kitap başka birisi tarafından ödünç alınmış.");
        }
        if (uye.Kitaplar.Count >= 3)
            throw new InvalidOperationException("Üye zaten 3 veya daha fazla kitaba sahip, alamaz.");

        // alınmamış ve 3'ten az kitabı varsa o kişiye ver.
        kitap.OduncAlindi();
        uye.Kitaplar.Add(kitap);

        Console.WriteLine($"{kitapAd} Kitabı, {uyeAd} üyesine verildi.");
    }

    public void IadeAl(string uyeAd, string kitapAd)
    {
        // üyeyi bul, yoksa hata
        Uye uye = UyeBul(uyeAd);
        // kitabı bul, yoksa hata
        Kitap kitap = KitapBul(kitapAd);

        // kitap ödünç alınmış mı?
        if (!kitap.OduncteMi)
            throw new InvalidOperationException("Kitabı kimse ödünç almamış, iade yapılamıyor.");

        if (!uye.Kitaplar.Contains(kitap))
            throw new InvalidOperationException("Kitabı başka bir üye ödünç almış, iade gerçekleşmedi.");

        decimal odenecekTutar = 0;
        int odenecekGunSayisi = 0;
        if (kitap.OduncTarihi is not null)
        {
            // 20 gün oldu ise, 6 dönecek.
            int gunFarki = (DateTime.Today - kitap.OduncTarihi.Value).Days - 14;
            // 6 ile 0 arasında en büyük değeri yani 6'yı dönecek, negatifse 0 dönecek.
            odenecekGunSayisi = Math.Max(0, gunFarki);

            odenecekTutar = odenecekGunSayisi * 5;
        }
        // iade al
        kitap.IadeAlindi();
        uye.Kitaplar.Remove(kitap);

        Console.WriteLine($"{kitapAd} kitabı iade alındı.");
        if (odenecekGunSayisi > 0)
        {
            Console.WriteLine($"{odenecekGunSayisi} gün gecikmiş, {odenecekTutar:C2} Ödemesi var.");
        }
    }
    public void KitapListele()
    {
        if (Kitaplar.Count <= 0) Console.WriteLine("Herhangi bir kitap eklenmedi...");
        for (int i = 0; i < Kitaplar.Count; i++)
        {
            Kitap kitap = Kitaplar[i];
            Console.WriteLine($"{i + 1}. {kitap.Ad} - {kitap.Yazar} ({(kitap.OduncteMi ? "Ödünçte" : "Rafta")})");
        }
    }
}