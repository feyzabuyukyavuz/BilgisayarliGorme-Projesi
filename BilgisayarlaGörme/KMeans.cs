using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BilgisayarliGorme
{
    public class KMeansSonucu
    {
        public BitmapSource IslenmisResim { get; set; }

        // 1D (Intensity) Sonuçları
        public double[] IlkMerkezler1D { get; set; }
        public double[] SonMerkezler1D { get; set; }

        // ND (RGB) Sonuçları
        public List<double[]> IlkMerkezlerND { get; set; }
        public List<double[]> SonMerkezlerND { get; set; }
    }

    internal struct PikselVerisi
    {
        public byte B, G, R;
    }

    public static class KMeans
    {
        private const double Epsilon = 1e-6;

        // ==================================================================
        // GÖREV 3: ÖKLİT 1D (YOĞUNLUK)
        // ==================================================================
        public static KMeansSonucu Uygula(BitmapSource griResim, int K)
        {
            KMeansSonucu sonuc = new KMeansSonucu();
            Random random = new Random();

            int genislik = griResim.PixelWidth;
            int yukseklik = griResim.PixelHeight;
            int stride = genislik * (griResim.Format.BitsPerPixel / 8);

            // 1. Pikselleri Al
            List<byte> tumPikseller = GetPikseller1D(griResim);

            // 2. Başlangıç Merkezleri
            double[] merkezler = new double[K];
            List<byte> secilenIlkMerkezler = new List<byte>();
            for (int i = 0; i < K; i++)
            {
                byte rastgeleDeger;
                do { rastgeleDeger = (byte)random.Next(0, 256); }
                while (secilenIlkMerkezler.Contains(rastgeleDeger));
                secilenIlkMerkezler.Add(rastgeleDeger);
                merkezler[i] = rastgeleDeger;
            }
            sonuc.IlkMerkezler1D = merkezler.OrderBy(m => m).ToArray();

            // 3. Algoritma Döngüsü
            int[] atamalar = new int[tumPikseller.Count];
            bool degisiklikOldu = true;
            int iterasyon = 0;
            int maksIterasyon = 100;

            while (degisiklikOldu && iterasyon < maksIterasyon)
            {
                degisiklikOldu = false;
                iterasyon++;

                // A. Atama
                for (int i = 0; i < tumPikseller.Count; i++)
                {
                    byte pikselDegeri = tumPikseller[i];
                    int enYakinMerkezIndex = 0;
                    double minMesafe = double.MaxValue;

                    for (int j = 0; j < K; j++)
                    {
                        double mesafe = Math.Abs(pikselDegeri - merkezler[j]);
                        if (mesafe < minMesafe) { minMesafe = mesafe; enYakinMerkezIndex = j; }
                    }

                    if (atamalar[i] != enYakinMerkezIndex) { atamalar[i] = enYakinMerkezIndex; degisiklikOldu = true; }
                }

                // B. Güncelleme
                for (int j = 0; j < K; j++)
                {
                    double toplam = 0;
                    int sayac = 0;
                    for (int i = 0; i < tumPikseller.Count; i++)
                    {
                        if (atamalar[i] == j) { toplam += tumPikseller[i]; sayac++; }
                    }
                    if (sayac > 0) merkezler[j] = toplam / sayac;
                    else merkezler[j] = (byte)random.Next(0, 256);
                }
            }

            // 4. Sonuç Hazırla
            // Burada DPI değerlerini manuel olarak 96.0 veriyoruz (Düzeltme Burada!)
            return SonucHazirla1D(sonuc, merkezler, atamalar, genislik, yukseklik, stride, 96.0, 96.0);
        }


        // ==================================================================
        // GÖREV 4: ÖKLİT ND (RENKLİ)
        // ==================================================================
        public static KMeansSonucu UygulaND(BitmapSource originalColorBitmap, int K)
        {
            KMeansSonucu sonuc = new KMeansSonucu();
            Random random = new Random();

            int genislik = originalColorBitmap.PixelWidth;
            int yukseklik = originalColorBitmap.PixelHeight;
            int stride = genislik * (originalColorBitmap.Format.BitsPerPixel / 8);

            List<PikselVerisi> tumPikseller = GetPiksellerND(originalColorBitmap);

            // Başlangıç Merkezleri
            List<double[]> merkezler = new List<double[]>(K);
            sonuc.IlkMerkezlerND = new List<double[]>();
            List<int> secilenIndexler = new List<int>();

            for (int i = 0; i < K; i++)
            {
                int rastgeleIndex;
                do { rastgeleIndex = random.Next(0, tumPikseller.Count); }
                while (secilenIndexler.Contains(rastgeleIndex));

                secilenIndexler.Add(rastgeleIndex);
                PikselVerisi p = tumPikseller[rastgeleIndex];
                double[] m = new double[] { p.B, p.G, p.R };
                merkezler.Add(m);
                sonuc.IlkMerkezlerND.Add(m);
            }

            // Algoritma
            int[] atamalar = new int[tumPikseller.Count];
            bool degisiklikOldu = true;
            int iterasyon = 0;
            int maksIterasyon = 100;

            while (degisiklikOldu && iterasyon < maksIterasyon)
            {
                degisiklikOldu = false;
                iterasyon++;

                // Atama
                for (int i = 0; i < tumPikseller.Count; i++)
                {
                    PikselVerisi p = tumPikseller[i];
                    int enYakin = 0;
                    double minMesafe = double.MaxValue;

                    for (int j = 0; j < K; j++)
                    {
                        double mesafe = Math.Sqrt(Math.Pow(p.B - merkezler[j][0], 2) + Math.Pow(p.G - merkezler[j][1], 2) + Math.Pow(p.R - merkezler[j][2], 2));
                        if (mesafe < minMesafe) { minMesafe = mesafe; enYakin = j; }
                    }
                    if (atamalar[i] != enYakin) { atamalar[i] = enYakin; degisiklikOldu = true; }
                }

                // Güncelleme
                for (int j = 0; j < K; j++)
                {
                    double sumB = 0, sumG = 0, sumR = 0;
                    int count = 0;
                    for (int i = 0; i < tumPikseller.Count; i++)
                    {
                        if (atamalar[i] == j) { sumB += tumPikseller[i].B; sumG += tumPikseller[i].G; sumR += tumPikseller[i].R; count++; }
                    }

                    if (count > 0) { merkezler[j][0] = sumB / count; merkezler[j][1] = sumG / count; merkezler[j][2] = sumR / count; }
                    else
                    {
                        PikselVerisi p = tumPikseller[random.Next(0, tumPikseller.Count)];
                        merkezler[j][0] = p.B; merkezler[j][1] = p.G; merkezler[j][2] = p.R;
                    }
                }
            }

            // Sonuç (DPI Düzeltmeli)
            return SonucHazirlaND(sonuc, merkezler, atamalar, genislik, yukseklik, stride, 96.0, 96.0);
        }


        // ==================================================================
        // GÖREV 5: MAHALANOBIS 1D (YOĞUNLUK)
        // ==================================================================
        public static KMeansSonucu UygulaMahalanobis1D(BitmapSource griResim, int K)
        {
            KMeansSonucu sonuc = new KMeansSonucu();
            Random random = new Random();

            int genislik = griResim.PixelWidth;
            int yukseklik = griResim.PixelHeight;
            int stride = genislik * (griResim.Format.BitsPerPixel / 8);

            List<byte> tumPikseller = GetPikseller1D(griResim);

            // Başlangıç Merkezleri
            double[] merkezler = new double[K];
            List<byte> secilenIlkMerkezler = new List<byte>();
            for (int i = 0; i < K; i++)
            {
                byte rnd; do { rnd = (byte)random.Next(0, 256); } while (secilenIlkMerkezler.Contains(rnd));
                secilenIlkMerkezler.Add(rnd); merkezler[i] = rnd;
            }
            sonuc.IlkMerkezler1D = merkezler.OrderBy(m => m).ToArray();

            // Algoritma
            int[] atamalar = new int[tumPikseller.Count];
            double[] varyanslar = Enumerable.Repeat(1.0, K).ToArray();
            bool degisiklikOldu = true;
            int iterasyon = 0;
            int maksIterasyon = 100;

            while (degisiklikOldu && iterasyon < maksIterasyon)
            {
                degisiklikOldu = false;
                iterasyon++;

                // Atama
                for (int i = 0; i < tumPikseller.Count; i++)
                {
                    byte p = tumPikseller[i];
                    int enYakin = 0;
                    double minMesafe = double.MaxValue;

                    for (int j = 0; j < K; j++)
                    {
                        double mesafe = Math.Pow(p - merkezler[j], 2) / (varyanslar[j] + Epsilon);
                        if (mesafe < minMesafe) { minMesafe = mesafe; enYakin = j; }
                    }
                    if (atamalar[i] != enYakin) { atamalar[i] = enYakin; degisiklikOldu = true; }
                }

                // Güncelleme
                for (int j = 0; j < K; j++)
                {
                    List<byte> kume = new List<byte>();
                    for (int i = 0; i < tumPikseller.Count; i++) if (atamalar[i] == j) kume.Add(tumPikseller[i]);

                    if (kume.Count > 1)
                    {
                        merkezler[j] = kume.Average(x => (double)x);
                        double varTop = kume.Sum(x => Math.Pow(x - merkezler[j], 2));
                        varyanslar[j] = varTop / (kume.Count - 1);
                    }
                    else
                    {
                        merkezler[j] = (byte)random.Next(0, 256);
                        varyanslar[j] = 1.0;
                    }
                }
            }

            // Sonuç (DPI Düzeltmeli)
            return SonucHazirla1D(sonuc, merkezler, atamalar, genislik, yukseklik, stride, 96.0, 96.0);
        }


        // ==================================================================
        // GÖREV 6: MAHALANOBIS ND (RENKLİ)
        // ==================================================================
        public static KMeansSonucu UygulaMahalanobisND(BitmapSource originalColorBitmap, int K)
        {
            KMeansSonucu sonuc = new KMeansSonucu();
            Random random = new Random();

            int genislik = originalColorBitmap.PixelWidth;
            int yukseklik = originalColorBitmap.PixelHeight;
            int stride = genislik * (originalColorBitmap.Format.BitsPerPixel / 8);

            List<PikselVerisi> tumPikseller = GetPiksellerND(originalColorBitmap);

            // Başlangıç Merkezleri
            List<double[]> merkezler = new List<double[]>(K);
            sonuc.IlkMerkezlerND = new List<double[]>();
            List<int> secilenIndexler = new List<int>();

            for (int i = 0; i < K; i++)
            {
                int rndIndex; do { rndIndex = random.Next(0, tumPikseller.Count); } while (secilenIndexler.Contains(rndIndex));
                secilenIndexler.Add(rndIndex);
                PikselVerisi p = tumPikseller[rndIndex];
                double[] m = new double[] { p.B, p.G, p.R };
                merkezler.Add(m); sonuc.IlkMerkezlerND.Add(m);
            }

            // Algoritma
            int[] atamalar = new int[tumPikseller.Count];
            List<double[]> varyanslar = new List<double[]>(K);
            for (int i = 0; i < K; i++) varyanslar.Add(new double[] { 1.0, 1.0, 1.0 });

            bool degisiklikOldu = true;
            int iterasyon = 0;
            int maksIterasyon = 100;

            while (degisiklikOldu && iterasyon < maksIterasyon)
            {
                degisiklikOldu = false;
                iterasyon++;

                // Atama
                for (int i = 0; i < tumPikseller.Count; i++)
                {
                    PikselVerisi p = tumPikseller[i];
                    int enYakin = 0;
                    double minMesafe = double.MaxValue;

                    for (int j = 0; j < K; j++)
                    {
                        double mesafe =
                            (Math.Pow(p.B - merkezler[j][0], 2) / (varyanslar[j][0] + Epsilon)) +
                            (Math.Pow(p.G - merkezler[j][1], 2) / (varyanslar[j][1] + Epsilon)) +
                            (Math.Pow(p.R - merkezler[j][2], 2) / (varyanslar[j][2] + Epsilon));

                        if (mesafe < minMesafe) { minMesafe = mesafe; enYakin = j; }
                    }
                    if (atamalar[i] != enYakin) { atamalar[i] = enYakin; degisiklikOldu = true; }
                }

                // Güncelleme
                for (int j = 0; j < K; j++)
                {
                    List<PikselVerisi> kume = new List<PikselVerisi>();
                    for (int i = 0; i < tumPikseller.Count; i++) if (atamalar[i] == j) kume.Add(tumPikseller[i]);

                    if (kume.Count > 1)
                    {
                        merkezler[j][0] = kume.Average(p => p.B);
                        merkezler[j][1] = kume.Average(p => p.G);
                        merkezler[j][2] = kume.Average(p => p.R);

                        varyanslar[j][0] = kume.Sum(p => Math.Pow(p.B - merkezler[j][0], 2)) / (kume.Count - 1);
                        varyanslar[j][1] = kume.Sum(p => Math.Pow(p.G - merkezler[j][1], 2)) / (kume.Count - 1);
                        varyanslar[j][2] = kume.Sum(p => Math.Pow(p.R - merkezler[j][2], 2)) / (kume.Count - 1);
                    }
                    else
                    {
                        PikselVerisi p = tumPikseller[random.Next(0, tumPikseller.Count)];
                        merkezler[j][0] = p.B; merkezler[j][1] = p.G; merkezler[j][2] = p.R;
                        varyanslar[j][0] = 1.0; varyanslar[j][1] = 1.0; varyanslar[j][2] = 1.0;
                    }
                }
            }

            // Sonuç (DPI Düzeltmeli)
            return SonucHazirlaND(sonuc, merkezler, atamalar, genislik, yukseklik, stride, 96.0, 96.0);
        }

        #region Yardımcı Metotlar

        private static List<byte> GetPikseller1D(BitmapSource griResim)
        {
            int genislik = griResim.PixelWidth;
            int yukseklik = griResim.PixelHeight;
            int stride = genislik * (griResim.Format.BitsPerPixel / 8);
            byte[] pikselVerisi = new byte[yukseklik * stride];
            griResim.CopyPixels(pikselVerisi, stride, 0);
            List<byte> tumPikseller = new List<byte>(genislik * yukseklik);
            for (int i = 0; i < pikselVerisi.Length; i += 4) tumPikseller.Add(pikselVerisi[i]);
            return tumPikseller;
        }

        private static List<PikselVerisi> GetPiksellerND(BitmapSource originalColorBitmap)
        {
            int genislik = originalColorBitmap.PixelWidth;
            int yukseklik = originalColorBitmap.PixelHeight;
            int stride = genislik * (originalColorBitmap.Format.BitsPerPixel / 8);
            byte[] pikselVerisi = new byte[yukseklik * stride];
            originalColorBitmap.CopyPixels(pikselVerisi, stride, 0);
            List<PikselVerisi> tumPikseller = new List<PikselVerisi>(genislik * yukseklik);
            for (int i = 0; i < pikselVerisi.Length; i += 4)
            {
                tumPikseller.Add(new PikselVerisi { B = pikselVerisi[i], G = pikselVerisi[i + 1], R = pikselVerisi[i + 2] });
            }
            return tumPikseller;
        }

        private static KMeansSonucu SonucHazirla1D(KMeansSonucu sonuc, double[] merkezler, int[] atamalar, int genislik, int yukseklik, int stride, double dpiX, double dpiY)
        {
            sonuc.SonMerkezler1D = merkezler.OrderBy(m => m).ToArray();
            byte[] sonucPikselleri = new byte[yukseklik * stride];
            int pikselSayaci = 0;
            for (int y = 0; y < yukseklik; y++)
            {
                for (int x = 0; x < genislik; x++)
                {
                    int atandigiKumeIndex = atamalar[pikselSayaci];
                    byte sonucRengi = (byte)merkezler[atandigiKumeIndex];
                    int index = (y * stride) + (x * 4);
                    sonucPikselleri[index] = sonucRengi;
                    sonucPikselleri[index + 1] = sonucRengi;
                    sonucPikselleri[index + 2] = sonucRengi;
                    sonucPikselleri[index + 3] = 255;
                    pikselSayaci++;
                }
            }
            sonuc.IslenmisResim = BitmapSource.Create(genislik, yukseklik, dpiX, dpiY, PixelFormats.Bgr32, null, sonucPikselleri, stride);
            return sonuc;
        }

        private static KMeansSonucu SonucHazirlaND(KMeansSonucu sonuc, List<double[]> merkezler, int[] atamalar, int genislik, int yukseklik, int stride, double dpiX, double dpiY)
        {
            sonuc.SonMerkezlerND = merkezler.ToList();
            byte[] sonucPikselleri = new byte[yukseklik * stride];
            int pikselSayaci = 0;
            for (int y = 0; y < yukseklik; y++)
            {
                for (int x = 0; x < genislik; x++)
                {
                    int atandigiKumeIndex = atamalar[pikselSayaci];
                    double[] sonucRengi = merkezler[atandigiKumeIndex];
                    int index = (y * stride) + (x * 4);
                    sonucPikselleri[index] = (byte)sonucRengi[0];
                    sonucPikselleri[index + 1] = (byte)sonucRengi[1];
                    sonucPikselleri[index + 2] = (byte)sonucRengi[2];
                    sonucPikselleri[index + 3] = 255;
                    pikselSayaci++;
                }
            }
            sonuc.IslenmisResim = BitmapSource.Create(genislik, yukseklik, dpiX, dpiY, PixelFormats.Bgr32, null, sonucPikselleri, stride);
            return sonuc;
        }
        #endregion
    }
}