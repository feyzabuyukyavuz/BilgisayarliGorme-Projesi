// Gerekli kütüphaneleri (namespace'leri) içeri aktarıyoruz.
using Microsoft.Win32;      // Dosya açma/kaydetme penceresi (OpenFileDialog) için
using System;               // Temel C# fonksiyonları (Random, Math vb.) için
using System.Windows;       // WPF'nin temel sınıfları (Window, RoutedEventArgs vb.) için
using System.Windows.Controls; // WPF kontrolleri (Canvas, ListBox vb.) için
using System.Windows.Media; // Renkler (Brushes), Piksel Formatları (PixelFormats), Nokta Koleksiyonu (PointCollection) için
using System.Windows.Media.Imaging; // Resim işleme sınıfları (BitmapSource, BitmapImage) için
using System.Windows.Shapes; // Şekil çizme sınıfları (Rectangle, Polyline, Line) için
using System.Linq;          // Liste/dizi işlemleri (.ToArray(), .OrderBy(), .Max() vb.) için
using System.Collections.Generic; // Genel koleksiyonlar (List<>) için

// Projemizin ana isim alanı (namespace)
namespace BilgisayarliGorme
{
    /// <summary>
    /// MainWindow.xaml (arayüz) dosyasının C# kod tarafı (code-behind).
    /// Kullanıcı etkileşimlerini (buton tıklamaları vb.) yönetir ve
    /// diğer sınıflardaki görüntü işleme fonksiyonlarını çağırır.
    /// </summary>
    public partial class MainWindow : Window // Window sınıfından türetilmiştir
    {
        // Global değişken: Yüklenen orijinal resmi Bgr32 formatında tutar.
        // Tüm metotlar bu değişkene erişebilir.
        BitmapSource originalBitmapSource;

        /// <summary>
        /// MainWindow sınıfının kurucu metodu (constructor).
        /// Pencere ilk oluşturulduğunda otomatik olarak çağrılır.
        /// </summary>
        public MainWindow()
        {
            // XAML'de tanımlanan tüm kontrolleri (butonlar, resim kutuları vb.) başlatır.
            // Bu satır olmadan arayüz elemanlarına koddan erişilemez.
            InitializeComponent();
        }

        // ==============================================================
        // GÖREV 1: RESİM YÜKLEME
        // ==============================================================
        /// <summary>
        // "Resim Yükle" butonuna tıklandığında çalışan metot.
        /// </summary>
        private void BtnResimYukle_Click(object sender, RoutedEventArgs e)
        {
            // Yeni bir dosya açma penceresi nesnesi oluştur
            OpenFileDialog openFileDialog = new OpenFileDialog();
            // Sadece belirli resim formatlarının görünmesini sağla
            openFileDialog.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            // Pencereyi göster ve kullanıcı "Aç" butonuna basarsa (ShowDialog() true dönerse)
            if (openFileDialog.ShowDialog() == true)
            {
                // Seçilen dosyanın tam yolunu al (örn: C:\Users\...)
                Uri fileUri = new Uri(openFileDialog.FileName);
                // Resmi diskten bir BitmapImage nesnesi olarak yükle
                BitmapImage bitmapImage = new BitmapImage(fileUri);

                // Resmi standart Bgr32 formatına dönüştür. Bu, her pikselin
                // Mavi, Yeşil, Kırmızı ve Alfa (şeffaflık) olmak üzere 4 byte
                // ile temsil edilmesini garanti eder. Tüm algoritmalarımız bu formata
                // göre yazıldığı için bu dönüşüm zorunludur.
                FormatConvertedBitmap formattedBitmap = new FormatConvertedBitmap(
                    bitmapImage,          // Dönüştürülecek resim
                    PixelFormats.Bgr32,   // Hedef format
                    null,                 // Renk paleti (gerekli değil)
                    0);                   // Alfa eşiği (gerekli değil)

                // Dönüştürülmüş resmi global değişkenimize ata
                originalBitmapSource = formattedBitmap;
                // Orijinal resmi soldaki Image kontrolünde göster
                ImageOriginal.Source = originalBitmapSource;

                // Yeni resim yüklendiğinde, önceki işlem sonuçlarını temizle:
                // Sağdaki resim kutusunu boşalt
                ImageProcessed.Source = null;
                // K-Means listelerini ve histogram grafiğini temizle (yardımcı metot)
                TemizleKMeansUI();
            }
        }

        // ==============================================================
        // GÖREV 1: GRİ FORMAT
        // ==============================================================
        /// <summary>
        // "Gri Format" butonuna tıklandığında çalışan metot.
        /// </summary>
        private void BtnGriFormat_Click(object sender, RoutedEventArgs e)
        {
            // Önce bir resim yüklenmiş mi diye kontrol et
            if (originalBitmapSource == null)
            {
                // Yüklenmemişse uyarı ver ve metottan çık
                MessageBox.Show("Önce bir resim yüklemelisiniz!");
                return;
            }
            // Griye çevirme işlemini GriyeCevirme.cs dosyasındaki Uygula metodu yapar.
            // Dönen gri resmi sağdaki Image kontrolünde göster.
            ImageProcessed.Source = GriyeCevirme.Uygula(originalBitmapSource);
            // Önceki K-Means sonuçlarını temizle
            TemizleKMeansUI();
        }

        // ==============================================================
        // GÖREV 2: HİSTOGRAM (ÇİZGİ GRAFİK)
        // ==============================================================
        /// <summary>
        // "Histogram" butonuna tıklandığında çalışan metot.
        /// </summary>
        private void BtnHistogram_Click(object sender, RoutedEventArgs e)
        {
            // İşlem yapılacak resmi sağdaki Image kontrolünden al.
            // 'as BitmapSource' ile tip dönüşümü yapıyoruz, eğer resim yoksa null olur.
            BitmapSource islenmisResim = ImageProcessed.Source as BitmapSource;

            // Eğer sağdaki resim kutusu boşsa (yani Gri Format'a basılmamışsa)
            if (islenmisResim == null)
            {
                MessageBox.Show("Histogramı hesaplamak için önce resmi 'Gri Format'a çevirmelisiniz!");
                return; // Metottan çık
            }

            // Histogram verisini (0-255 arası her ton için piksel sayısı)
            // Histogram.cs dosyasındaki Hesapla metodu ile alıyoruz.
            int[] histogramVerisi = Histogram.Hesapla(islenmisResim);

            // Çizim işlemi burada (UI elemanlarına eriştiği için MainWindow'da kalmalı)

            // Grafiği ölçeklemek için histogramdaki en yüksek piksel sayısını buluyoruz.
            int maksPikselSayisi = 0;
            // Linq kullanmadan Max() bulma (daha temel C#):
            if (histogramVerisi.Length > 0)
            { // Dizi boş değilse
                maksPikselSayisi = histogramVerisi[0]; // İlk elemanı max kabul et
                for (int i = 1; i < histogramVerisi.Length; i++)
                { // Diğerlerini kontrol et
                    if (histogramVerisi[i] > maksPikselSayisi)
                    { // Daha büyük varsa
                        maksPikselSayisi = histogramVerisi[i]; // Yeni max bu
                    }
                }
            }

            // Önceki çizimleri ve K-Means listelerini temizle
            TemizleKMeansUI();

            // Canvas'ın XAML'de tanımlanan genişlik ve yüksekliğini al
            double canvasGenislik = CanvasHistogram.Width;   // (örn: 300)
            double canvasYukseklik = CanvasHistogram.Height; // (örn: 190)

            // Eğer resim tamamen siyahsa veya bir hata oluşmuşsa (max 0 ise)
            if (maksPikselSayisi == 0) return; // Sıfıra bölme hatası vermemek için çık

            // X eksenindeki her bir ton seviyesi için ne kadar genişlik düşeceğini hesapla
            double xAralik = canvasGenislik / 256.0; // örn: 300 / 256 = ~1.17 piksel

            // Çizgi grafiğin köşe noktalarını (Point) tutacak bir koleksiyon oluştur
            PointCollection noktalar = new PointCollection();

            // Her bir ton seviyesi (i = 0'dan 255'e kadar) için döngü
            for (int i = 0; i < 256; i++)
            {
                // X koordinatı: Ton seviyesinin Canvas üzerindeki yatay konumu
                // (i + 0.5) kullanarak çubuğun/noktanın ortasına denk getiriyoruz.
                double x = (i + 0.5) * xAralik;

                // Y koordinatı: Piksel sayısını Canvas yüksekliğine oranla hesapla.
                // WPF'de Y ekseni yukarıdan aşağıya arttığı için (0 en üst),
                // bulunan yüksekliği toplam yükseklikten çıkararak alttan başlamasını sağlıyoruz.
                double y = canvasYukseklik - (((double)histogramVerisi[i] / maksPikselSayisi) * canvasYukseklik);

                // Hesaplanan (x, y) koordinatını nokta koleksiyonuna ekle
                noktalar.Add(new Point(x, y));
            }

            // Tüm noktaları içeren bir Polyline (çoklu çizgi) nesnesi oluştur
            Polyline histogramCizgisi = new Polyline
            {
                Points = noktalar,             // Çizginin köşe noktaları
                Stroke = Brushes.DarkRed,      // Çizgi rengi (Koyu Kırmızı)
                StrokeThickness = 2            // Çizgi kalınlığı
            };

            // Oluşturulan çizgiyi Canvas'a ekle (ekranda görünmesini sağla)
            CanvasHistogram.Children.Add(histogramCizgisi);

            // --- İsteğe bağlı: Görselleştirmeyi iyileştirmek için eksenleri çiz ---
            // Dikey Eksen (Y) - Sol kenar çizgisi
            Line yEkseni = new Line
            {
                X1 = 0,
                Y1 = 0,               // Başlangıç (sol üst)
                X2 = 0,
                Y2 = canvasYukseklik, // Bitiş (sol alt)
                Stroke = Brushes.Gray,        // Renk (Gri)
                StrokeThickness = 1           // Kalınlık
            };
            CanvasHistogram.Children.Add(yEkseni); // Ekle

            // Yatay Eksen (X) - Alt kenar çizgisi
            Line xEkseni = new Line
            {
                X1 = 0,
                Y1 = canvasYukseklik, // Başlangıç (sol alt)
                X2 = canvasGenislik,
                Y2 = canvasYukseklik, // Bitiş (sağ alt)
                Stroke = Brushes.Gray,
                StrokeThickness = 1
            };
            CanvasHistogram.Children.Add(xEkseni); // Ekle
        }


        // ==============================================================
        // GÖREV 7: KENAR BULMA
        // ==============================================================
        /// <summary>
        // "Kenar Bulma" butonuna tıklandığında çalışan metot.
        /// </summary>
        private void BtnKenarBulma_Click(object sender, RoutedEventArgs e)
        {
            // Resim yüklenmiş mi kontrolü
            if (originalBitmapSource == null)
            {
                MessageBox.Show("Önce bir resim yüklemelisiniz!");
                return;
            }
            // Kenar bulma işlemini KenarBulma.cs dosyasındaki Uygula metodu yapar.
            // Dönen kenar resmini sağdaki Image kontrolünde göster.
            ImageProcessed.Source = KenarBulma.Uygula(originalBitmapSource);
            // Önceki K-Means sonuçlarını temizle
            TemizleKMeansUI();
        }

        // ==============================================================
        // GÖREV 3: K-Means (Öklit - Yoğunluk / Gri Ton)
        // ==============================================================
        /// <summary>
        // "K-Means (Öklit - Yoğunluk)" butonuna tıklandığında çalışan metot.
        /// </summary>
        private void BtnKMeansIntensity_Click(object sender, RoutedEventArgs e)
        {
            // 1D (Yoğunluk) K-Means için resmin gri olduğundan emin ol.
            // Bu yardımcı metot, eğer resim gri değilse otomatik olarak çevirir.
            BitmapSource griResim = OtomatikGriyeCevir();
            // Eğer OtomatikGriyeCevir null dönerse (resim yüklenmemişse), metottan çık.
            if (griResim == null) return;

            // Kullanıcının girdiği K değerini al ve doğrula (yardımcı metot).
            int kDegeri = KDegeriniAl();
            // Eğer K değeri geçersizse (0 döndüyse), metottan çık.
            if (kDegeri == 0) return;

            // 1D limit kontrolü: Gri resimde max 256 ton vardır.
            if (kDegeri > 256)
            {
                MessageBox.Show("Yoğunluk (1D) K-Means için 'K' değeri 256'dan büyük olamaz.");
                return;
            }

            // Önceki K-Means sonuçlarını ve grafiği temizle (yardımcı metot).
            TemizleKMeansUI();

            // K-Means algoritmasını KMeans.cs'teki Uygula metodu ile çalıştır.
            KMeansSonucu sonuc = KMeans.Uygula(griResim, kDegeri);

            // Dönen sonuçtaki işlenmiş (kümelenmiş) resmi sağdaki kutuda göster.
            ImageProcessed.Source = sonuc.IslenmisResim;
            // Dönen sonuçtaki başlangıç ve bitiş merkezlerini ("T" değerlerini)
            // listelere doldur (yardımcı metot).
            GuncelleListeleri1D(sonuc, kDegeri);
        }

        // ==============================================================
        // GÖREV 4: K-Means (Öklit - ND / Renkli)
        // ==============================================================
        /// <summary>
        // "K-Means (Öklit - ND Renkli)" butonuna tıklandığında çalışan metot.
        /// </summary>
        private void BtnKMeansND_Click(object sender, RoutedEventArgs e)
        {
            // ND (Renkli) K-Means için orijinal resme ihtiyacımız var. Yüklü mü?
            if (originalBitmapSource == null)
            {
                MessageBox.Show("K-Means (ND) uygulamak için önce bir resim yüklemelisiniz!");
                return;
            }
            // K değerini al ve doğrula.
            int kDegeri = KDegeriniAl();
            if (kDegeri == 0) return;

            // ND limit kontrolü: Toplam piksel sayısı kadar olabilir.
            int toplamPiksel = originalBitmapSource.PixelWidth * originalBitmapSource.PixelHeight;
            if (kDegeri > toplamPiksel)
            {
                MessageBox.Show($"'K' değeri toplam piksel sayısından ({toplamPiksel}) büyük olamaz.");
                return;
            }

            // Arayüzü temizle.
            TemizleKMeansUI();

            // K-Means algoritmasını KMeans.cs'teki UygulaND metodu ile çalıştır.
            // Bu metot doğrudan orijinal renkli resmi kullanır.
            KMeansSonucu sonuc = KMeans.UygulaND(originalBitmapSource, kDegeri);

            // Sonuçları göster (resim ve listeler).
            ImageProcessed.Source = sonuc.IslenmisResim;
            GuncelleListeleriND(sonuc, kDegeri); // ND için farklı bir listeleme metodu
        }

        // ==============================================================
        // GÖREV 5: K-Means (Mahalanobis - Yoğunluk / Gri Ton)
        // ==============================================================
        /// <summary>
        // "K-Means (Mahalanobis - Yoğunluk)" butonuna tıklandığında çalışan metot.
        /// </summary>
        private void BtnKMeansMahalanobis_Click(object sender, RoutedEventArgs e)
        {
            // 1D Mahalanobis de gri resim üzerinde çalışır.
            BitmapSource griResim = OtomatikGriyeCevir();
            if (griResim == null) return;

            // K değerini al ve doğrula.
            int kDegeri = KDegeriniAl();
            if (kDegeri == 0) return;

            if (kDegeri > 256)
            {
                MessageBox.Show("Yoğunluk (1D) K-Means için 'K' değeri 256'dan büyük olamaz.");
                return;
            }

            // Arayüzü temizle.
            TemizleKMeansUI();

            // K-Means algoritmasını KMeans.cs'teki UygulaMahalanobis1D metodu ile çalıştır.
            KMeansSonucu sonuc = KMeans.UygulaMahalanobis1D(griResim, kDegeri);

            // Sonuçları göster (resim ve 1D listeler).
            ImageProcessed.Source = sonuc.IslenmisResim;
            GuncelleListeleri1D(sonuc, kDegeri);
        }

        // ==============================================================
        // GÖREV 6: K-Means (Mahalanobis - ND / Renkli)
        // ==============================================================
        /// <summary>
        // "K-Means (Mahalanobis - ND Renkli)" butonuna tıklandığında çalışan metot.
        /// </summary>
        private void BtnKMeansMahalanobisND_Click(object sender, RoutedEventArgs e)
        {
            // ND Mahalanobis de orijinal renkli resim üzerinde çalışır.
            if (originalBitmapSource == null)
            {
                MessageBox.Show("K-Means (ND) uygulamak için önce bir resim yüklemelisiniz!");
                return;
            }
            // K değerini al ve doğrula.
            int kDegeri = KDegeriniAl();
            if (kDegeri == 0) return;

            int toplamPiksel = originalBitmapSource.PixelWidth * originalBitmapSource.PixelHeight;
            if (kDegeri > toplamPiksel)
            {
                MessageBox.Show($"'K' değeri toplam piksel sayısından ({toplamPiksel}) büyük olamaz.");
                return;
            }

            // Arayüzü temizle.
            TemizleKMeansUI();

            // K-Means algoritmasını KMeans.cs'teki UygulaMahalanobisND metodu ile çalıştır.
            KMeansSonucu sonuc = KMeans.UygulaMahalanobisND(originalBitmapSource, kDegeri);

            // Sonuçları göster (resim ve ND listeler).
            ImageProcessed.Source = sonuc.IslenmisResim;
            GuncelleListeleriND(sonuc, kDegeri);
        }


        // ==============================================================
        // YARDIMCI METOTLAR (Helper Methods)
        // Kod tekrarını önlemek ve okunabilirliği artırmak için kullanılırlar.
        // ==============================================================

        /// <summary>
        /// K Değeri TextBox'ını ('TextBoxK' isimli kontrol) okur,
        /// tamsayıya çevirmeye çalışır ve geçerli bir aralıkta olup olmadığını kontrol eder.
        /// </summary>
        /// <returns>Geçerli bir K değeri (2-256 arası), değilse 0 döner.</returns>
        private int KDegeriniAl()
        {
            // int.TryParse: Metni sayıya çevirmeye çalışır, başarısız olursa false döner.
            // kDegeri <= 1: Küme sayısı en az 2 olmalı.
            // kDegeri > 256: Çok fazla küme performansı düşürebilir ve mantıksız olabilir.
            if (!int.TryParse(TextBoxK.Text, out int kDegeri) || kDegeri <= 1)
            {
                MessageBox.Show("Lütfen geçerli bir 'K' sayısı girin (örn: 2, 3, 5...)");
                return 0; // 0, geçersiz bir değer olduğunu belirtir.
            }
            // Sayı geçerliyse, değeri döndür.
            return kDegeri;
        }

        /// <summary>
        /// K-Means işlemi öncesinde veya başka bir işlem yapıldığında
        /// ilgili arayüz elemanlarını (listeler ve histogram grafiği) temizler.
        /// </summary>
        private void TemizleKMeansUI()
        {
            // 'ListRandomT' isimli ListBox'ın içindeki tüm öğeleri siler.
            ListRandomT.Items.Clear();
            // 'ListFinalT' isimli ListBox'ın içindeki tüm öğeleri siler.
            ListFinalT.Items.Clear();
            // 'CanvasHistogram' isimli Canvas'ın üzerine çizilmiş tüm şekilleri (çizgi, eksenler) siler.
            CanvasHistogram.Children.Clear();
        }

        /// <summary>
        /// 1D (Yoğunluk/Gri) üzerinde çalışacak K-Means metotları (Öklit Intensity, Mahalanobis Intensity)
        /// çağrılmadan önce, sağdaki 'ImageProcessed' kutusunda gri formatlı bir resim
        /// olduğundan emin olur. Eğer yoksa, 'BtnGriFormat_Click' metodunu otomatik olarak
        /// tetikleyerek resmi griye çevirir.
        /// </summary>
        /// <returns>İşlem için kullanılacak gri formatlı BitmapSource'u veya resim yüklenmemişse null döner.</returns>
        private BitmapSource OtomatikGriyeCevir()
        {
            // Orijinal resim hiç yüklenmemişse hata ver ve null dön.
            if (originalBitmapSource == null)
            {
                MessageBox.Show("Önce bir resim yüklemelisiniz!");
                return null;
            }

            // Sağdaki işlenmiş resim kutusundaki resmi al.
            BitmapSource islenmisResim = ImageProcessed.Source as BitmapSource;

            // Eğer sağdaki kutu boşsa VEYA sağdaki kutudaki resim orijinal resmin aynısıysa
            // (yani henüz Gri Format'a basılmamışsa veya başka bir işlem yapılmışsa)
            if (islenmisResim == null || islenmisResim == originalBitmapSource)
            {
                // 'BtnGriFormat_Click' metodunu manuel olarak çağır.
                // (sender ve e argümanları bu durumda önemli değil, null geçilebilir)
                BtnGriFormat_Click(null, null);
                // Şimdi sağdaki kutuda gri resim olmalı, onu tekrar al.
                islenmisResim = ImageProcessed.Source as BitmapSource;
            }

            // Kullanılacak gri resmi döndür.
            return islenmisResim;
        }

        /// <summary>
        /// 1D (Gri) K-Means sonuçlarını ('KMeansSonucu' nesnesinden) alır
        /// ve arayüzdeki 'ListRandomT' ve 'ListFinalT' ListBox'larına formatlı olarak ekler.
        /// </summary>
        /// <param name="sonuc">KMeans.Uygula veya UygulaMahalanobis1D'den dönen sonuç nesnesi.</param>
        /// <param name="kDegeri">Kullanıcının girdiği küme sayısı.</param>
        private void GuncelleListeleri1D(KMeansSonucu sonuc, int kDegeri)
        {
            // Başlangıç merkezleri listesine başlık ekle
            ListRandomT.Items.Add($"--- {kDegeri} adet rastgele 'T' değeri ---");
            // Eğer sonuç nesnesinde başlangıç merkezleri varsa (null değilse)
            if (sonuc.IlkMerkezler1D != null)
            {
                // Her bir merkez değeri için döngü
                foreach (double merkez in sonuc.IlkMerkezler1D)
                {
                    // Değeri "Gri: XX.YY" formatında listeye ekle (F2: virgülden sonra 2 basamak)
                    ListRandomT.Items.Add($"Gri: {merkez:F2}");
                }
            }

            // Nihai merkezler listesine başlık ekle
            ListFinalT.Items.Add($"--- {kDegeri} adet nihai 'T' değeri ---");
            // Eğer sonuç nesnesinde nihai merkezler varsa
            if (sonuc.SonMerkezler1D != null)
            {
                // Her bir merkez değeri için döngü
                foreach (double merkez in sonuc.SonMerkezler1D)
                {
                    // Değeri "Gri: XX.YY" formatında listeye ekle
                    ListFinalT.Items.Add($"Gri: {merkez:F2}");
                }
            }
        }

        /// <summary>
        /// ND (Renkli) K-Means sonuçlarını ('KMeansSonucu' nesnesinden) alır
        /// ve arayüzdeki 'ListRandomT' ve 'ListFinalT' ListBox'larına formatlı olarak ekler.
        /// </summary>
        /// <param name="sonuc">KMeans.UygulaND veya UygulaMahalanobisND'den dönen sonuç nesnesi.</param>
        /// <param name="kDegeri">Kullanıcının girdiği küme sayısı.</param>
        private void GuncelleListeleriND(KMeansSonucu sonuc, int kDegeri)
        {
            // Başlangıç merkezleri listesine başlık ekle
            ListRandomT.Items.Add($"--- {kDegeri} adet rastgele 'T' değeri (B,G,R) ---");
            // Eğer sonuç nesnesinde başlangıç merkezleri varsa
            if (sonuc.IlkMerkezlerND != null)
            {
                // Her bir merkez (3 elemanlı double dizisi) için döngü
                foreach (double[] merkez in sonuc.IlkMerkezlerND)
                {
                    // Değerleri "B:X, G:Y, R:Z" formatında listeye ekle
                    // Rastgele seçilen başlangıç değerleri pikselden geldiği için tam sayıdır (F0).
                    ListRandomT.Items.Add($"B:{merkez[0]:F0}, G:{merkez[1]:F0}, R:{merkez[2]:F0}");
                }
            }

            // Nihai merkezler listesine başlık ekle
            ListFinalT.Items.Add($"--- {kDegeri} adet nihai 'T' değeri (B,G,R) ---");
            // Eğer sonuç nesnesinde nihai merkezler varsa
            if (sonuc.SonMerkezlerND != null)
            {
                // Her bir merkez için döngü
                foreach (double[] merkez in sonuc.SonMerkezlerND)
                {
                    // Değerleri "B:X.XX, G:Y.YY, R:Z.ZZ" formatında listeye ekle
                    // Nihai merkezler ortalama olduğu için ondalıklı olabilir (F2).
                    ListFinalT.Items.Add($"B:{merkez[0]:F2}, G:{merkez[1]:F2}, R:{merkez[2]:F2}");
                }
            }
        }
    } // MainWindow sınıfının sonu
} // namespace BilgisayarliGorme'nin sonu