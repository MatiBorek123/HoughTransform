using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HoughTransform.Services
{
    internal class SobelFilter
    {
        public Point[] Edges { get; private set; }
        public SobelFilter(Bitmap img, int threads, int bytesPP, int threshold)
        {
            int width = img.Width;
            int height = img.Height;
            threads = Math.Min(threads, height);

            Rectangle rect = new Rectangle(0, 0, width, height);

            // Lock the bitmap's bits for read/write access
            BitmapData data = img.LockBits(
                rect, ImageLockMode.ReadWrite, img.PixelFormat);

            List<Point>[] localEdgesList = new List<Point>[threads];
            Thread[] workers = new Thread[threads];

            try
            {
                IntPtr scan0 = data.Scan0;
                int stride = data.Stride;

                for (int i = 0; i < threads; i++)
                {
                    int startY = i * height / threads;
                    int endY = (i + 1) * height / threads;

                    List<Point> edges = new List<Point>();
                    localEdgesList[i] = edges;

                    workers[i] = new Thread(() =>
                        ApplySobelFilter(
                            scan0, stride, width,
                            bytesPP, startY, endY, edges, threshold));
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

            int totalEdges = 0;

            foreach (var edges in localEdgesList)
            {
                totalEdges += edges.Count;
            }

            Edges = new Point[totalEdges];

            int offset = 0;
            foreach (var edges in localEdgesList)
            {
                edges.CopyTo(Edges, offset);
                offset += edges.Count;
            }
        }


        private unsafe void ApplySobelFilter(
            IntPtr scan0, int stride, int width,
            int bPP, int startY, int endY, List<Point> localEdges, int thresh)
        {
            byte* ptr = (byte*)scan0.ToPointer();

            for (int y = startY; y < endY; y++)
            {
                byte* current = ptr + y * stride + bPP;
                byte* top = current - stride;
                byte* bottom = current + stride;

                for (int x = 1; x < width - 1; x++)
                {
                    /*
                     * Sobel operator kernels:
                     * Gx = [-1 0 1
                     *       -2 0 2
                     *       -1 0 1]
                     * Gy = [1  2   1
                     *       0  0   0
                     *      -1 -2  -1]
                     */

                    int gx = -top[-bPP] + top[bPP]
                        + -2 * current[-bPP] + 2 * current[bPP]
                        + -bottom[-bPP] + bottom[bPP];

                    int gy = top[-bPP] + 2 * top[0] + top[bPP]
                        - bottom[-bPP] - 2 * bottom[0] - bottom[bPP];

                    int magnitude = (int)Math.Sqrt(gx * gx + gy * gy);

                    if(magnitude > thresh)
                    {
                        localEdges.Add(new Point(x, y));
                    }

                    top += bPP;
                    current += bPP;
                    bottom += bPP;

                }
            }
        }
    }
}
