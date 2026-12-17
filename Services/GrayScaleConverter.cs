using System;
using System.Drawing;
using System.Drawing.Imaging;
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
                IntPtr scan0 = data.Scan0;
                int stride = data.Stride;

                Thread[] workers = new Thread[threads];

                for (int i = 0; i < threads; i++)
                {
                    int startY = i * height / threads;
                    int endY = (i + 1) * height / threads;

                    workers[i] = new Thread(() =>
                        ConvertToGrayScale(
                            scan0, stride, width,
                            bytesPerPixel, startY, endY));
                }

                int startedThreads = 0;

                try
                {
                    for (; startedThreads < threads; startedThreads++)
                    {
                        workers[startedThreads].Start();
                    }
                }
                finally
                {
                    for (int i = 0; i < startedThreads; i++)
                    {
                        workers[i].Join();
                    }
                }
            }
            finally
            {
                img.UnlockBits(data);
            }
        }

        private unsafe void ConvertToGrayScale(
            IntPtr scan0, int stride, int width,
            int bytesPerPixel, int startY, int endY)
        {
            byte* ptr = (byte*)scan0.ToPointer();

            for (int y = startY; y < endY; y++)
            {
                byte* row = ptr + y * stride;

                for (int x = 0; x < width; x++)
                {
                    byte* pixel = row + x * bytesPerPixel;

                    byte grayValue = (byte)(
                        pixel[2] * 0.299 +
                        pixel[1] * 0.587 +
                        pixel[0] * 0.114);

                    pixel[0] = grayValue;
                    pixel[1] = grayValue;
                    pixel[2] = grayValue;
                }
            }
        }
    }
}