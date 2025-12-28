using System.Windows.Media.Imaging; // Resim işleme sınıflarını (BitmapSource vb.) kullanmak için gerekli kütüphane
using System.Linq; // Dizi üzerinde işlem yapmak için (gerekirse) gerekli kütüphane

namespace BilgisayarliGorme // Projenin ana isim alanı
{
    /// <summary>
    /// Bir resmin histogramını (ton dağılımını) hesaplayan yardımcı sınıf.
    /// </summary>
    public static class Histogram
    {
        // Bu metot, gri formatta bir resim alır ve histogram verisini (hangi tondan kaç piksel olduğunu) hesaplar.
        // Geriye 256 elemanlı bir tamsayı dizisi döndürür.
        public static int[] Hesapla(BitmapSource griBitmap)
        {
            // 1. ADIM: Resmin genişliğini al (piksel cinsinden)
            int genislik = griBitmap.PixelWidth;

            // 2. ADIM: Resmin yüksekliğini al (piksel cinsinden)
            int yukseklik = griBitmap.PixelHeight;

            // 3. ADIM: 'Stride' değerini hesapla.
            // Stride, resmin bir satırının bellekte kapladığı byte sayısıdır.
            // Formül: (Genişlik * Piksel Başına Düşen Bit Sayısı) / 8
            int stride = genislik * (griBitmap.Format.BitsPerPixel / 8);

            // 4. ADIM: Resmin tüm piksel verilerini tutacak bir byte dizisi oluştur.
            // Dizinin boyutu: Yükseklik * Stride (yani toplam byte sayısı)
            byte[] pikselVerisi = new byte[yukseklik * stride];

            // 5. ADIM: Resimdeki pikselleri bu diziye kopyala.
            // Bu işlem, pikseller üzerinde hızlıca işlem yapabilmemizi sağlar.
            griBitmap.CopyPixels(pikselVerisi, stride, 0);

            // 6. ADIM: Histogram dizisini oluştur.
            // Gri tonlamalı resimlerde piksel değerleri 0 (siyah) ile 255 (beyaz) arasındadır.
            // Bu yüzden 256 elemanlı bir diziye ihtiyacımız var.
            // index 0 -> Siyah piksellerin sayısı
            // index 255 -> Beyaz piksellerin sayısı
            int[] histogram = new int[256];

            // 7. ADIM: Resmin her bir pikselini dolaş (İç içe döngü ile)
            for (int y = 0; y < yukseklik; y++) // Her satır için dön
            {
                for (int x = 0; x < genislik; x++) // Satırdaki her sütun (piksel) için dön
                {
                    // Şu anki pikselin byte dizisindeki indeksini hesapla.
                    // Her piksel bellekte 4 byte yer kaplar (Bgr32 formatında: Mavi, Yeşil, Kırmızı, Alfa).
                    int index = (y * stride) + (x * 4);

                    // Resim zaten gri formatta olduğu için Mavi, Yeşil ve Kırmızı kanallarının değeri aynıdır.
                    // Bu yüzden herhangi birini (örneğin ilk byte olan Maviyi) okumamız yeterlidir.
                    byte griDeger = pikselVerisi[index];

                    // 8. ADIM: Okunan bu gri değerin histogram dizisindeki karşılığını 1 artır.
                    // Örneğin pikselin değeri 150 ise, histogram[150] değeri bir artar.
                    histogram[griDeger]++;
                }
            }

            // 9. ADIM: Hesaplanan histogram dizisini geriye döndür.
            return histogram;
        }
    }
}