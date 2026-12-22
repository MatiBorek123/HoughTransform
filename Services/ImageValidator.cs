using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace HoughTransform.Services
{
    internal static class ImageValidator
    {
        private const long MaxFileSizeBytes = 50L * 1024 * 1024;
        private const int MaxWidth = 8192;
        private const int MaxHeight = 8192;
        private const long MaxPixelCount = 25_000_000L;

        private static readonly byte[] JpegSignature = {0xFF, 0xD8, 0xFF};

        private static readonly byte[] PngSignature = {0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A};

        private static readonly byte[] BmpSignature = {0x42, 0x4D};

        public static bool TryValidate(string filePath, Stream stream, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(filePath))
            {
                errorMessage = "No file selected.";
                return false;
            }

            if (stream == null ||
                !stream.CanRead ||
                !stream.CanSeek)
            {
                errorMessage = "The image stream is unavailable.";
                return false;
            }

            try
            {
                return IsImageValid(filePath, stream, out errorMessage);
            }
            catch (IOException)
            {
                errorMessage = "Cannot read the image file.";
                return false;
            }
            catch (ArgumentException)
            {
                errorMessage = "The image file is invalid or corrupted.";
                return false;
            }
            catch (ExternalException)
            {
                errorMessage = "The image cannot be decoded.";
                return false;
            }
        }

        private static bool IsImageValid(string filePath, Stream stream, out string errorMessage)
        {
            if (!IsFileSizeValid(stream.Length, out errorMessage))
            {
                return false;
            }

            string extension = Path.GetExtension(filePath);

            ImageFormat expectedFormat =
                GetExpectedFormat(extension);

            if (expectedFormat == null)
            {
                errorMessage =
                    "Unsupported format. Allowed: JPG, JPEG, PNG, BMP.";

                return false;
            }

            ImageFormat detectedFormat = DetectFormat(stream);

            if (!expectedFormat.Equals(detectedFormat))
            {
                errorMessage =
                    "File content does not match its extension.";

                return false;
            }

            if (!IsImageDataValid(stream, expectedFormat, out errorMessage))
            {
                return false;
            }

            stream.Position = 0;

            return true;
        }

        private static bool IsFileSizeValid(long fileSize, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (fileSize == 0)
            {
                errorMessage = "File is empty.";
                return false;
            }

            if (fileSize > MaxFileSizeBytes)
            {
                errorMessage =
                    $"File is too large ({fileSize / 1048576d:F2} MiB). Maximum size is {MaxFileSizeBytes / 1048576} MiB.";

                return false;
            }

            return true;
        }

        private static ImageFormat GetExpectedFormat(string extension)
        {
            switch (extension.ToLowerInvariant())
            {
                case ".jpg":
                case ".jpeg":
                    return ImageFormat.Jpeg;

                case ".png":
                    return ImageFormat.Png;

                case ".bmp":
                    return ImageFormat.Bmp;

                default:
                    return null;
            }
        }

        private static ImageFormat DetectFormat(Stream stream)
        {
            byte[] header = new byte[8];

            stream.Position = 0;

            int totalRead = 0;

            while (totalRead < header.Length)
            {
                int bytesRead = stream.Read(header, totalRead, header.Length - totalRead);

                if (bytesRead == 0)
                    break;

                totalRead += bytesRead;
            }

            if (MatchesSignature(header, totalRead, PngSignature))
            {
                return ImageFormat.Png;
            }

            if (MatchesSignature(header, totalRead, JpegSignature))
            {
                return ImageFormat.Jpeg;
            }

            if (MatchesSignature(header, totalRead, BmpSignature))
            {
                return ImageFormat.Bmp;
            }

            return null;
        }

        private static bool MatchesSignature(byte[] header, int bytesRead, byte[] signature)
        {
            return bytesRead >= signature.Length && header.Take(signature.Length).SequenceEqual(signature);
        }

        private static bool IsImageDataValid(Stream stream, ImageFormat expectedFormat, out string errorMessage)
        {
            stream.Position = 0;

            try
            {
                using (Image image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true))
                {
                    if (!image.RawFormat.Equals(expectedFormat))
                    {
                        errorMessage =
                            "Decoded image format is invalid.";

                        return false;
                    }

                    return AreDimensionsValid(
                        image.Width,
                        image.Height,
                        out errorMessage);
                }
            }
            catch (OutOfMemoryException)
            {
                errorMessage = "The image is corrupted or there is insufficient memory to load it.";

                return false;
            }
        }

        private static bool AreDimensionsValid(int width, int height, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (width <= 0 || height <= 0)
            {
                errorMessage = "Invalid image dimensions.";
                return false;
            }

            if (width > MaxWidth || height > MaxHeight)
            {
                errorMessage =
                    $"Image dimensions are too large " +
                    $"({width}x{height}). " +
                    $"Maximum: {MaxWidth}x{MaxHeight}.";

                return false;
            }

            long pixelCount = (long)width * height;

            if (pixelCount > MaxPixelCount)
            {
                errorMessage =
                    $"Image has too many pixels ({pixelCount:N0}). " +
                    $"Maximum: {MaxPixelCount:N0}.";

                return false;
            }

            return true;
        }
    }
}