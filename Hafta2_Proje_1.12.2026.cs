

//2. HAFTA 1.12.2026--LAB SONRASI REVİZE EDİLMİŞ VERSİYON.2

//Cihaz sınıfı abstract sınıf olarak alacağım.Çünkü her sistem kendi özelliğini barındırıyor.
//Ayrıca interfaceler tanımlayacağım.
//Bu yaptığımız işlemle de refactoring yapmış oluyoruz geçen hafta yaptıklarımızı güncelleyerek . Bu işleme de refactoring deniyor.
//hepsinin ayrı özelliği olduğpu için enuma gerek kalmıyor.

using System;
using System.Collections.Generic;
//enum yapısını kaldırdık.Her yapıya kendine özel olarak bir class tanımladığımız için gerek kalmadı.

interface IAyarlanabilir //benden istenen interface yapısını oluşturdum.
{
    void Ayarla(int yeniDeger); //geçerli değerde true, geçersiz değerde false döner.Böylece kullanıcıya doğru mesajı verebiliyoruz.
}

//BURADA AÇMA VE KAPAMA FONKSİYONLARI NEREDEYSE AYNI. ASLINDA BİR YARDIMCI FONKSİYON İLE İKİSİNİ DAHA TEMİZ BİR ŞEKİLDE YAZABİLİRDİK.
//AKLIMIZIN BİR KENARINDA DURUYOR.
abstract class Cihaz // Ortak özelliklerimizi taşıyan abstract class'ımı oluşturdum.
{
    public int Kimlik { get; protected set; } //alt sınıftaki constructorlar kullanabilsin diye protected olarak güncelledim.
    public string Ad { get; protected set; } //alt sınıftaki constructorlar kullanabilsin diye protected olarak güncelledim.
    public bool AcikMi { get; protected set; }//alt sınıftaki constructorlar kullanabilsin diye protected olarak güncelledim.

    public Cihaz()
    {
        AcikMi = false; //Cihaz başlangıçta kapalı olacak şekilde ayarladım.
    }

    public void Ac() //Açma fonksiyonunu ek bir else yapısı kullanmadan oluşturuyorum.AÇMA ÖZELLİĞİ KORUNUYOR!!!
    {
        if (AcikMi)
        {
            Console.WriteLine("Cihaz acik durumda!");
            return;//son derste üstünde durduğumuz clean code yapısı ile yazıldı.Aksi takdirde else yapısı da koda dahil edilecekti.
        }
        AcikMi = true;
        Console.WriteLine("Cihaz aciliyor.");
    }

    public void Kapat()//Kapatma fonksiyonunu ek bir else yapısı kullanmadan oluşturuyorum.KAPATMA ÖZELLİĞİ KORUNUYOR!!!
    {
        if (!AcikMi)
        {
            Console.WriteLine("Cihaz zaten kapali durumda!");
            return;//son derste üstünde durduğumuz clean code yapısı ile yazıldı.Aksi takdirde else yapısı da koda dahil edilecekti.
        }
        AcikMi = false;
        Console.WriteLine("Cihaz kapatiliyor!!");
    }

    public virtual void BilgileriGoster()//bilgileri gösterme fonksiyonunu tanımlıyorum.Aynı zamanda menü görüntüsünü de oluşturuyorum.
                                         //Alt sınıflarda genişletme yapmakiçin virtual olarak yaptım.
    {//diğer classlar içerisindeki yapılarım çalışsın diye bu fonksiyonu virtual olarak güncelledim.
        Console.WriteLine("-------------");
        Console.WriteLine("\n");
        Console.WriteLine("Kimlik:" + Kimlik);
        Console.WriteLine("Ad:" + Ad);
        Console.WriteLine("Cihaz durumu:" + (AcikMi ? "Acik" : "Kapali"));//son derste üstünde durduğumuz clean code ile yazıldı.
        //aksi takdirde if else yapısı ile de yazabilirdik.
    }
}

//bu kod özelinde switch-case yapısı içerisinde kodları yığmak istemedim.Çünkü o şekilde olunca main fonksiyonu çok uzun oluyor.
//Bu da istediğimiz bir durum değil.O sebepten sadece gerekli fonksiyonları yazıp tanımlamaları main dışarısında program içerisinde yapıyorum.

class Lamba : Cihaz, IAyarlanabilir //Gerekli kalıtım işlemlerini sağlıyorum.
{
    public int Parlaklik { get; private set; } //Lambaya parlaklık özelliği ekledim.Ayrıca da  dışarıdan değiştirilmesin diye private set olarak güncelledim.

    public Lamba(int kimlik, string ad)
    {//Lambaya ait constructor yapısını oluşturuyorum.
        if (string.IsNullOrWhiteSpace(ad)) //gereki kontrolümü sağlıyorum.
        {
            throw new ArgumentException("HATA!!! Cihaz adi bos olamaz!!!");
        }

        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
        Parlaklik = 50;
    }

    public void Ayarla(int yeniDeger) //Interface yapısının lambadaki karşılığını oluşturdum.
    {
        if (yeniDeger < 1 || yeniDeger > 100) // Yalnızca belirli aralıktaki değerlerin kontrolünü sağlıyorum.
        {
            Console.WriteLine("Gecersiz bir parlaklik degeri girdiniz.Mevcut deger guncellenmedi!");
            return; //geçersiz değerde atama yapılmaz, mevcut parlaklık korunur.
        }

        Parlaklik = yeniDeger; //Eğer geçerli aralıktaysa yeni değere atama yapıyorum.
        Console.WriteLine("Parlaklik degeri basariyla guncellendi!!");
        return;
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine("-------------");
        Console.WriteLine("\n");
        Console.WriteLine("Kimlik:" + Kimlik);
        Console.WriteLine("Ad:" + Ad);
        Console.WriteLine("Tur: Lamba");//enum yerine her türdeki cihaza özel çıktı için bu şekilde fonksiyonumu güncelliyorum.
        Console.WriteLine("Cihaz durumu:" + (AcikMi ? "Acik" : "Kapali"));
        Console.WriteLine("Parlaklik: %" + Parlaklik); //Parlaklık bilgisi veriyoruz.
    }
}

class Klima : Cihaz, IAyarlanabilir //Ayarlanabilme arayüzünü kullanacağız!
{
    public int HedefSicaklik { get; private set; } //Hedef sıcaklık bilgisi ekledik.

    public Klima(int kimlik, string ad) 
    {
        if (string.IsNullOrWhiteSpace(ad)) //Boş ad kontrolü yapıyorum.
        {
            throw new ArgumentException("HATA!!! Cihaz adi bos olamaz!!!");
        }

        Kimlik = kimlik; 
        Ad = ad; 
        AcikMi = false; //Cihaz kapalı olarak başlıyor!
        HedefSicaklik = 24; //Başlangıç değerini istenen değer ile başlatıyorum!
    }

    public void Ayarla(int yeniDeger) //Ayarlanabilme özelliğine Klima da erişim sağlayacak o yüzden bu arayüzü kullanıyoruz!
    {
        if (yeniDeger < 16 || yeniDeger > 30) //istenen değerleri kontrol ediyorum.
        {
            Console.WriteLine("Gecersiz bir deger girdiniz.Mevcut deger degisimi yapilmadi!");
            return; //Lamba yapısında yaptığımız gibi istenen değerler dışındaki değerler için işlem yapılmaz.
        }

        HedefSicaklik = yeniDeger; //İstenen aralıktaysa değer güncellenir.
        Console.WriteLine("Istenen sicaklik degeri basariyla uygulandi!!");
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine("-------------");
        Console.WriteLine("\n");
        Console.WriteLine("Kimlik:" + Kimlik);
        Console.WriteLine("Ad:" + Ad);
        Console.WriteLine("Tur: Klima"); //Enum yapısını kaldırdığım için her cihaz için güncelleme yaıyorum.
        Console.WriteLine("Cihaz durumu:" + (AcikMi ? "Acik" : "Kapali"));
        Console.WriteLine("Hedef Sicaklik: " + HedefSicaklik + " °C"); //Hedef sıcaklık bilgisini de gösteriyoruz.
    }
}

class GuvenlikSistemi : Cihaz //Cihazdan türeyen bir güvenlik sistemi var ve interface yapısını içermiyor!!!
{
    public GuvenlikSistemi(int kimlik, string ad) //Constructor yapımı oluşturuyorum.
    {
        if (string.IsNullOrWhiteSpace(ad)) //Boşluk kontrolünü sağlıyorum.
        {
            throw new ArgumentException("HATA!!! Cihaz adi bos olamaz!!!");
        }

        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public override void BilgileriGoster() //abstract classtaki fonksiyonumu tıpkı lamba ve klimada olduğu gibi override ediyorum.
                                           //zaten kalıtım işlemi yaptığımız için bu işlemi yapabilirim.Bunun interface yapısıyla bir bağlantısı yok.
    {
        Console.WriteLine("-------------");
        Console.WriteLine("\n");
        Console.WriteLine("Kimlik:" + Kimlik);
        Console.WriteLine("Ad:" + Ad);
        Console.WriteLine("Tur: GuvenlikSistemi"); //Enum yapısını kaldırdığım için her cihaz için güncelleme yaıyorum.
        Console.WriteLine("Cihaz durumu:" + (AcikMi ? "Acik" : "Kapali"));
    }
}

class Program
{
    static void Main(string[] args)
    {

        //Cihazlarımızı saklamak için list tutmamız isteniyor.O sebepten ötürü lst ile tutuyoruz.
        List<Cihaz> cihazlar = new List<Cihaz>();

        //While döngüsü kullanmayı seçtiğim için kullanıcının seçim değerini ilk olarak boş bir değere atıyorum.
        //ilk kez çalışmasını sağlamak için.

        int secim = 0;

        //Menümü oluşturuyorum.
        while (secim != 6) //Cihaz ayarlama sekmesini ekleyip menümü güncelliyorum !!!
        {
            Console.WriteLine("-----------------");
            Console.WriteLine("");
            Console.WriteLine("1- Cihazları Listeleme: ");
            Console.WriteLine("2- Yeni Cihaz Ekleme");
            Console.WriteLine("3- Cihaz Acma: ");
            Console.WriteLine("4- Cihaz Kapama: ");
            Console.WriteLine("5- Cihaz Ayarla");
            Console.WriteLine("6- Programdan Cikis: \n");
            Console.Write("Seciminiz: ");//alt satıra geçip görüntü bozulmasın diye mevcut satırdan devam ediyorum.

            //bizden istenen try-catch yapısını oluşturuyoruz.Gerekli kontrolleri sağlayıp programın çökmesini engelleyip anlamlı çıktılar için.

            try
            {
                secim = int.Parse(Console.ReadLine());//kullanıcıdan seçim değerini alıp bir değişkene atıyorum.
                switch (secim)//biraz sonra tanımlayacağımız fonksiyonları burada çağırıyoruz.
                {
                    case 1:
                        CihazlariListeleme(cihazlar);
                        break;

                    case 2:
                        CihazEkleme(cihazlar);
                        break;

                    case 3:
                        CihazAcma(cihazlar);
                        break;

                    case 4:
                        CihazKapatma(cihazlar);
                        break;

                    case 5:
                        CihazAyarlama(cihazlar);
                        break;

                    case 6:
                        Console.WriteLine("Programdan cikiliyor...");
                        break;

                    default:
                        Console.WriteLine("Gecersiz secim! 1-6 arasi bir deger giriniz.");//menü içerisindeki sayılar dışındaki değerler için gerekli çıktı.
                        break;
                        //Yukarıda da göründüğü gibi switch case yapısı basit olması istendiğinden hem çok temiz görünüyor.
                        //Hem de clean code prensiplerine uygun olmuş oluyor.
                        //Aksi durumlarda kod çok karışık olacaktı ve main çok uzun olacaktı.
                        //Şu anki durumunda her şey olması gerektiği gibi.
                }
            }
            catch (FormatException)//Eğer sayı dışında bir değer girilirse try-catch mekanizması programı kapatmak yerine çıktı verecek ve program hata vermeyecek.
            {
                Console.WriteLine("Gecersiz giris! Lutfen sayi giriniz.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
            }
        }
    }

    static void CihazlariListeleme(List<Cihaz> cihazlar)//bizden istenen şekilde cihazları liste olarak tutuyorum.
    {
        if (cihazlar.Count == 0) //eğer cihaz sayısı 0 ise gerekli çıktıyı veriyorum.
        {
            Console.WriteLine("Kayitli cihaz bulunmamaktadir.");
            return;
        }

        foreach (Cihaz cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();//cihazları loop ile dolanarak bilgileri ekrana yazdırıyoruz.
        }
    }

    static void CihazEkleme(List<Cihaz> cihazlar)//yeni cihaz eklemek için fonksiyon tanımlıyorum.Listeye ekleme yapabilmek için cihaz listesini parametre olarak alıyorum.
    {
        Console.Write("Kimlik giriniz: ");//arayüz düzgün olsun diye alt satıra geçmiyorum write olarak bıraktım.
        int kimlik = int.Parse(Console.ReadLine());//yeni öğrendiğim kullanıcını girdisinin tür dönüşüm işlemini gerçekleştiriyorum.
        if (kimlik <= 0) //kimlik değişkeninin negatif olma durumunun kontrolünü sağlıyorum.
        {
            Console.WriteLine("Kimlik pozitif bir sayi olmalidir!");
            return;
        }
        //Eğer girilen değer sayı değilse FormatException oluşur ve Main'deki catch yakalar.
        // Ayni kimlige sahip ikinci bir cihaz eklenmesini engelliyoruz
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)//bizden istenen durumun kontrolünü sağlıyorum.
            {//eğer girilen kimliğe sahip bir cihaz varsa ikinciyi ekleme  işlemini engelliyorum.
                Console.WriteLine("Bu kimlige sahip bir cihaz zaten mevcut!");
                return;
            }
        }

        Console.Write("Ad giriniz: ");
        string ad = Console.ReadLine();//ad çıktısı için kullanıcıdan bir ad alıyorum.

        Console.WriteLine("Tur seciniz\n 0-> GuvenlikSistemi");//eklenen cihazın türü kullanıcıya sunuuluyor.
        Console.WriteLine("1-> Lamba ");
        Console.WriteLine("2-> Klima");
        Console.Write("Seciminiz: ");
        int turSecim = int.Parse(Console.ReadLine());//girilen değeri int olarak yukarıda yaptığım gibi çeviriyorum.

        Cihaz yeniCihaz; //soyut cihaz olarak referans oluşturdum.

        if (turSecim == 0)
        {
            yeniCihaz = new GuvenlikSistemi(kimlik, ad);
        }
        else if (turSecim == 1)
        {
            yeniCihaz = new Lamba(kimlik, ad);
        }
        else if (turSecim == 2)
        {
            yeniCihaz = new Klima(kimlik, ad);
        }
        else
        {
            Console.WriteLine("Gecersiz cihaz turu!");
            return;
        }

        cihazlar.Add(yeniCihaz);//listeye ekliyorum.
        Console.WriteLine("Cihaz basariyla eklendi.");
    }

    static void CihazAcma(List<Cihaz> cihazlar)//listeyi parametre verek açma fonksiyonunu hazırlıyorum.
    {
        Console.Write("Acilacak cihaz kimligini giriniz: ");
        int kimlik = int.Parse(Console.ReadLine());//Tekrardan gerekli tür dönüşümünün sağlıyorum.

        foreach (Cihaz cihaz in cihazlar)//loop ile cihazları dönüp  idsi girilen cihazı bulup önceden tanımladığım cihaz açma fonksiyonunu çağırıyorum.
        {
            if (cihaz.Kimlik == kimlik)
            {
                cihaz.Ac();
                return;
            }
        }

        // Olmayan cihaz için hata mesajı veriyorum.
        Console.WriteLine("Girilen kimlige sahip bir cihaz bulunamadi!");
    }

    static void CihazKapatma(List<Cihaz> cihazlar)//açma'da kullandığımız mantığın aynısını kapatmak için de kuruyoruz.
    {
        Console.Write("Kapatilacak cihaz kimligini giriniz: ");
        int kimlik = int.Parse(Console.ReadLine());//Tekrar tür dönüşümü.

        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
            {
                cihaz.Kapat();
                return;
            }
        }

        // Olmayan cihaz icin hata mesajı veriyoruz ve kodu bitiriyoruz.
        Console.WriteLine("Girilen kimlige sahip bir cihaz bulunamadi!");
    }

    static void CihazAyarlama(List<Cihaz> cihazlar)//Az önce menüde güncellediğimiz cihaz ayarlama sekmesinin gerekli ayarlamalarını yapalım.
    {
        //İlk önce genelde olduğu ve bizden istendiği gibi kimlik alıyoruz.
        Console.Write("Ayarlanacak cihaz kimligini giriniz: ");
        int kimlik = int.Parse(Console.ReadLine());//Yine gerekli tür dönüşümü.Sayı değilse Main'deki catch yakalar.

        Cihaz bulunanCihaz = null;
        foreach (Cihaz cihaz in cihazlar)//loop ile kimliği girilen cihazı arıyorum.
        {
            if (cihaz.Kimlik == kimlik)
            {
                bulunanCihaz = cihaz;
                break;
            }
        }

        //Eğer cihazı bulamama durumu olursa diye kullanıcıya bilgi veriyoruz.Bu da bizden 9.madde-b kısmında istenen özellik. 
        if (bulunanCihaz == null)
        {
            Console.WriteLine("Girilen kimlige sahip bir cihaz bulunamadi!");
            return;
        }

        //Sistem seçildiğinde bunun ayarlanabilir olmadığını yazıyoruz.
        //Güvenlik sistemi IAyarlanabilir'i uygulamadığı için "as" ile dönüşüm null olur.
        if (bulunanCihaz is not IAyarlanabilir ayarlanabilirCihaz)
        {
            Console.WriteLine("Bu cihaz ayarlanabilme ozelligine sahip degildir!!");
            return;
        }

        //Kapalı olan cihazların ayarlanmalarını engelliyorum.
        if (!bulunanCihaz.AcikMi)
        {
            Console.WriteLine("Kapali cihaz ayarlanamaz!Lutfen ilk olarak cihazinizi aciniz.");
            return;
        }

        //Seçilecek olan cihaz türüne göre değişecek olan verileri seçiyorum.
        if (bulunanCihaz is Lamba)
        {
            Console.Write("Lutfen yeni parlaklik degerini giriniz (1-100): ");
        }
        else
        {
            Console.Write("Lütfen hedef sicaklik degerini giriniz (16-30): ");
        }

        int yeniDeger = int.Parse(Console.ReadLine());

        //Geçersiz değer girilince değişimi engelliyoruz.
        ayarlanabilirCihaz.Ayarla(yeniDeger);
    }
