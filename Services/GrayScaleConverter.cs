using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;

namespace HoughTransform.Services
{
    internal class GrayScaleConverter
    {
        public GrayScaleConverter(Bitmap img, int threads)
        {
            if (threads < 1)
                throw new ArgumentOutOfRangeException(nameof(threads));

            int width = img.Width;
            int height = img.Height;

            threads = Math.Min(threads, height);

            int bytesPerPixel;

            switch (img.PixelFormat)
            {
                case PixelFormat.Format24bppRgb:
                    bytesPerPixel = 3;
                    break;

                case PixelFormat.Format32bppArgb:
                case PixelFormat.Format32bppRgb:
                    bytesPerPixel = 4;
                    break;

                default:
                    throw new NotSupportedException(
                        "Nieobsługiwany format obrazu.");
            }

            Rectangle rect = new Rectangle(0, 0, width, height);

            BitmapData data = img.LockBits(
                rect, ImageLockMode.ReadWrite, img.PixelFormat);

            try
            {
                int rowSize = width * bytesPerPixel;
                byte[] pixels = new byte[rowSize * height];

                // Pobranie pikseli obrazu
                for (int y = 0; y < height; y++)
                {
                    Marshal.Copy(
                        IntPtr.Add(data.Scan0, y * data.Stride),
                        pixels, y * rowSize, rowSize);
                }

                Thread[] workers = new Thread[threads];

                // Utworzenie i uruchomienie wątków
                for (int i = 0; i < threads; i++)
                {
                    int startY = i * height / threads;
                    int endY = (i + 1) * height / threads;

                    workers[i] = new Thread(() =>
                        ConvertToGrayScale(
                            pixels, width, bytesPerPixel, startY, endY));

                    workers[i].Start();
                }

                // Oczekiwanie na zakończenie wątków
                foreach (Thread worker in workers)
                {
                    worker.Join();
                }

                // Zapis przetworzonych pikseli
                for (int y = 0; y < height; y++)
                {
                    Marshal.Copy(
                        pixels, y * rowSize,
                        IntPtr.Add(data.Scan0, y * data.Stride),
                        rowSize);
                }
            }
            finally
            {
                img.UnlockBits(data);
            }
        }

        private void ConvertToGrayScale(
            byte[] pixels, int width, int bytesPerPixel,
            int startY, int endY)
        {
            for (int y = startY; y < endY; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = (y * width + x) * bytesPerPixel;

                    byte b = pixels[index];
                    byte g = pixels[index + 1];
                    byte r = pixels[index + 2];

                    byte grayValue = (byte)(
                        r * 0.299 +
                        g * 0.587 +
                        b * 0.114);

                    pixels[index] = grayValue;
                    pixels[index + 1] = grayValue;
                    pixels[index + 2] = grayValue;
                }
            }
        }
    }
}