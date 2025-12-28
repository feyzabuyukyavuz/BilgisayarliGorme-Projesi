using System.Windows.Media; // Piksel formatları için
using System.Windows.Media.Imaging; // BitmapSource ve resim işleme sınıfları için

namespace BilgisayarliGorme
{
    /// <summary>
    /// Renkli bir resmi gri tonlamalı (black & white) bir resme dönüştüren yardımcı sınıf.
    /// </summary>
    public static class GriyeCevirme
    {
        /// <summary>
        /// Verilen renkli resmi alır ve her pikselin renk değerlerini
        /// "Luminosity" (Parlaklık) yöntemine göre hesaplayarak griye çevirir.
        /// </summary>
        /// <param name="originalBitmapSource">Dönüştürülecek renkli kaynak resim.</param>
        /// <returns>Griye dönüştürülmüş yeni bir BitmapSource nesnesi.</returns>
        public static BitmapSource Uygula(BitmapSource originalBitmapSource)
        {
            // 1. ADIM: Resmin boyut bilgilerini al
            int genislik = originalBitmapSource.PixelWidth;
            int yukseklik = originalBitmapSource.PixelHeight;

            // 2. ADIM: 'Stride' hesaplama: Bir satırdaki piksellerin bellekte kapladığı byte sayısı.
            // Formül: (Genişlik * Piksel Başına Bit Sayısı) / 8
            int stride = genislik * (originalBitmapSource.Format.BitsPerPixel / 8);

            // 3. ADIM: Orijinal resmin tüm piksel verilerini tutacak bir byte dizisi oluştur.
            // Boyut: Yükseklik * Stride
            byte[] pikselVerisi = new byte[yukseklik * stride];

            // 4. ADIM: Resmin piksellerini bu diziye kopyala.
            originalBitmapSource.CopyPixels(pikselVerisi, stride, 0);

            // 5. ADIM: Yeni oluşacak gri resim için boş bir byte dizisi hazırla.
            byte[] griPikselVerisi = new byte[yukseklik * stride];

            // 6. ADIM: Her bir pikseli tek tek dolaş (İç içe döngü: Yükseklik -> Genişlik)
            for (int y = 0; y < yukseklik; y++)
            {
                for (int x = 0; x < genislik; x++)
                {
                    // Şu anki pikselin dizideki başlangıç indeksini bul.
                    // Her piksel 4 byte (Mavi, Yeşil, Kırmızı, Alfa) kaplar.
                    int index = (y * stride) + (x * 4);

                    // Pikselin renk kanallarını oku (Bgr32 formatı sırası: B, G, R, A)
                    byte mavi = pikselVerisi[index];
                    byte yesil = pikselVerisi[index + 1];
                    byte kirmizi = pikselVerisi[index + 2];
                    byte alfa = pikselVerisi[index + 3]; // Şeffaflık değeri

                    // 7. ADIM: Gri Değeri Hesapla (Luminosity Yöntemi)
                    // İnsan gözü yeşil renge daha hassas olduğu için ağırlıklı ortalama alınır.
                    // Formül: (R * 0.299) + (G * 0.587) + (B * 0.114)
                    byte griDeger = (byte)((kirmizi * 0.299) + (yesil * 0.587) + (mavi * 0.114));

                    // 8. ADIM: Yeni dizideki pikselin tüm renk kanallarına (B, G, R) AYNI gri değeri ata.
                    // Bir rengin R=G=B olması, onun gri tonlarında (akromatik) olması demektir.
                    griPikselVerisi[index] = griDeger;     // Mavi
                    griPikselVerisi[index + 1] = griDeger; // Yeşil
                    griPikselVerisi[index + 2] = griDeger; // Kırmızı
                    griPikselVerisi[index + 3] = alfa;     // Orijinal şeffaflığı koru
                }
            }

            // 9. ADIM: Hesaplanan gri piksel dizisinden yeni bir BitmapSource (WPF resmi) oluştur ve döndür.
            BitmapSource griBitmap = BitmapSource.Create(
                genislik, yukseklik,
                originalBitmapSource.DpiX, originalBitmapSource.DpiY, // Orijinal DPI'ı koru
                PixelFormats.Bgr32, // Yine aynı formatı kullanıyoruz (ama renkler gri)
                null,
                griPikselVerisi,
                stride
            );

            return griBitmap;
        }
    }
}