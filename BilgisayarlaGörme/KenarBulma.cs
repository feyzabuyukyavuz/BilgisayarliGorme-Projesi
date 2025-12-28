using System; // Matematiksel işlemler (Karekök, Üs alma vb.) için gerekli
using System.Windows.Media; // Renkler ve Piksel Formatları için
using System.Windows.Media.Imaging; // Resim işleme sınıfları (BitmapSource) için

namespace BilgisayarliGorme
{
    /// <summary>
    /// Resimdeki kenarları (ani renk değişimlerini) Sobel Operatörü kullanarak bulan yardımcı sınıf.
    /// </summary>
    public static class KenarBulma
    {
        /// <summary>
        /// Verilen renkli veya gri resme Sobel kenar bulma filtresi uygular.
        /// </summary>
        /// <param name="originalBitmapSource">İşlenecek orijinal resim.</param>
        /// <returns>Kenarların beyaz, arka planın siyah olduğu yeni bir BitmapSource (kenar haritası).</returns>
        public static BitmapSource Uygula(BitmapSource originalBitmapSource)
        {
            // --- 1. ADIM: HAZIRLIK VE GRİYE ÇEVİRME ---
            // Kenar bulma algoritmaları tek kanal (gri tonlama) üzerinde daha verimli çalışır.

            // Resmin genişlik ve yüksekliğini al
            int genislik = originalBitmapSource.PixelWidth;
            int yukseklik = originalBitmapSource.PixelHeight;

            // 'Adım Sayısı' (Stride): Bir satırdaki piksellerin bellekte kapladığı toplam bayt sayısıdır.
            // Formül: (Genişlik * Piksel Başına Düşen Bit Sayısı) / 8
            int adimSayisi = genislik * (originalBitmapSource.Format.BitsPerPixel / 8);

            // Orijinal resmin piksellerini tutacak bayt dizisini oluştur
            // Boyut: Yükseklik * Adım Sayısı
            byte[] orijinalPikseller = new byte[yukseklik * adimSayisi];
            originalBitmapSource.CopyPixels(orijinalPikseller, adimSayisi, 0);

            // Sadece gri ton değerlerini tutacak, işlem yapması daha kolay olan bir dizi oluştur.
            // (Her piksel için sadece 1 bayt yeterlidir)
            byte[] griPikselDegerleri = new byte[genislik * yukseklik];

            // Resmi piksel piksel dolaşarak griye çevir
            for (int y = 0; y < yukseklik; y++)
            {
                for (int x = 0; x < genislik; x++)
                {
                    // Orijinal dizideki pikselin konumunu bul (4 kanal: Mavi, Yeşil, Kırmızı, Alfa)
                    int index = (y * adimSayisi) + (x * 4);

                    byte mavi = orijinalPikseller[index];
                    byte yesil = orijinalPikseller[index + 1];
                    byte kirmizi = orijinalPikseller[index + 2];

                    // Parlaklık (Luminosity) formülü ile gri değeri hesapla
                    // (İnsan gözünün renk hassasiyetine göre ağırlıklandırılmıştır)
                    // Gri dizisine kaydet: y * genislik + x (Tek boyutlu indeksleme)
                    griPikselDegerleri[y * genislik + x] = (byte)((kirmizi * 0.299) + (yesil * 0.587) + (mavi * 0.114));
                }
            }

            // --- 2. ADIM: SOBEL OPERATÖRÜ TANIMLAMA ---
            // Sobel, resimdeki dikey ve yatay değişimleri (gradyanları) bulmak için 3x3'lük matrisler kullanır.

            // Sonuç resim için bayt dizisi (Yine Bgr32 formatında olacak, yani her piksel 4 bayt)
            byte[] kenarPikselleri = new byte[yukseklik * adimSayisi];

            // Gx Matrisi: Dikey kenarları (yatay yöndeki değişimleri) bulur.
            int[,] sobelX = new int[,] {
                { -1, 0, 1 },
                { -2, 0, 2 },
                { -1, 0, 1 }
            };

            // Gy Matrisi: Yatay kenarları (dikey yöndeki değişimleri) bulur.
            int[,] sobelY = new int[,] {
                { -1, -2, -1 },
                {  0,  0,  0 },
                {  1,  2,  1 }
            };

            // --- 3. ADIM: FİLTRE UYGULAMA (KONVOLÜSYON) ---
            // Resmin içindeki her pikseli dolaş.
            // DİKKAT: En dıştaki kenar piksellerini (ilk/son satır ve sütun) atlıyoruz,
            // çünkü onların 3x3'lük tam bir komşuluğu yoktur.
            for (int y = 1; y < yukseklik - 1; y++)
            {
                for (int x = 1; x < genislik - 1; x++)
                {
                    double gradyanX = 0; // Yatay değişim miktarı
                    double gradyanY = 0; // Dikey değişim miktarı

                    // 3x3'lük komşuluk (kernel) üzerinde dolaş
                    // ky ve kx: -1, 0, +1 değerlerini alarak merkez pikselin etrafına bakar
                    for (int ky = -1; ky <= 1; ky++)
                    {
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            // Komşu pikselin gri değerini al
                            byte komsuPiksel = griPikselDegerleri[(y + ky) * genislik + (x + kx)];

                            // Matris çarpımı yap (Piksel Değeri * Filtre Değeri) ve topla
                            gradyanX += komsuPiksel * sobelX[ky + 1, kx + 1];
                            gradyanY += komsuPiksel * sobelY[ky + 1, kx + 1];
                        }
                    }

                    // --- 4. ADIM: GRADYAN BÜYÜKLÜĞÜNÜ (KENAR GÜCÜNÜ) HESAPLA ---
                    // Toplam değişim (hipotenüs), Gx ve Gy vektörlerinin bileşkesidir.
                    // Pisagor teoremi: G = Karekök(Gx^2 + Gy^2)
                    double magnitUd = Math.Sqrt(Math.Pow(gradyanX, 2) + Math.Pow(gradyanY, 2));

                    // Değer 255'i aşarsa 255'e sabitle (Clamp işlemi), çünkü bir renk değeri max 255 olabilir.
                    if (magnitUd > 255) magnitUd = 255;

                    // Hesaplanan büyüklüğü bayt'a çevir.
                    // Siyah (0) -> Düz alan (değişim yok), Beyaz (255) -> Keskin kenar (büyük değişim)
                    byte sonucDeger = (byte)magnitUd;

                    // Sonuç piksellerine ata (Mavi, Yeşil ve Kırmızı kanallarına aynı değeri vererek gri ton oluştur)
                    int anaPikselIndex = (y * adimSayisi) + (x * 4);
                    kenarPikselleri[anaPikselIndex] = sonucDeger;     // Mavi Kanalı
                    kenarPikselleri[anaPikselIndex + 1] = sonucDeger; // Yeşil Kanalı
                    kenarPikselleri[anaPikselIndex + 2] = sonucDeger; // Kırmızı Kanalı
                    kenarPikselleri[anaPikselIndex + 3] = 255;        // Alfa Kanalı (Tam görünür/Opak)
                }
            }

            // 5. ADIM: Hesaplanan piksel dizisinden yeni bir BitmapSource resmi oluştur ve döndür
            BitmapSource kenarBitmap = BitmapSource.Create(
                genislik, yukseklik,
                originalBitmapSource.DpiX, originalBitmapSource.DpiY,
                PixelFormats.Bgr32, // Resim formatı
                null, // Palet (yok)
                kenarPikselleri, // Oluşturduğumuz kenar verisi
                adimSayisi // Bir satırın bayt uzunluğu (stride)
            );

            return kenarBitmap;
        }
    }
}