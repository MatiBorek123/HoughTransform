using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace HoughTransform.Models
{
    /// <summary>
    /// Represents an image model that handles loading and validating images.
    /// </summary>
    public class ImageModel
    {
        // Constants for validation 
        private const long MaxFileSize = 50L * 1024 * 1024; // 50 MB
        private const int MaxWidth = 8192; // Maximum width in pixels
        private const int MaxHeight = 8192; // Maximum height in pixels
        private const long MaxPixels = 25000000L; // Maximum total pixels (width * height)

        private static readonly byte[] JpegSig = { 0xFF, 0xD8, 0xFF };
        private static readonly byte[] PngSig = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        private static readonly byte[] BmpSig = { 0x42, 0x4D }; // "BM"

        /// Enum to represent detected image formats
        private enum DetectedFormat { Unknown, Jpeg, Png, Bmp }

        public int PixelFormatSize = 0;

        /// Property to hold the loaded image
        public Bitmap ImageLoaded { get; set; } = null;

        /// <summary>
        /// Validates an already opened image stream. The stream is NOT closed
        /// and its position is reset to 0 on success, so it can be passed to Load().
        /// </summary>
        /// <param name="filePath">The path to the image file.</param>
        /// <param name="fs">The file stream for the image file.</param>
        /// <param name="errorMessage">The error message if validation fails.</param>
        /// <returns>True if the image is valid, otherwise false.</returns>
        public bool IsImageValid(string filePath, FileStream fs, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(filePath))
            {
                errorMessage = "No file selected.";
                return false;
            }

            if (fs == null)
            {
                errorMessage = "The file could not be opened.";
                return false;
            }

            // Extension – preliminary filter only, not proof of the format
            string ext = Path.GetExtension(filePath)?.ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp")
            {
                errorMessage = "Unsupported file format. Allowed: JPG, JPEG, PNG, BMP.";
                return false;
            }

            // Empty file
            if (fs.Length == 0)
            {
                errorMessage = "File is empty.";
                return false;
            }

            // Size limit
            if (fs.Length > MaxFileSize)
            {
                errorMessage = $"File is too large ({fs.Length / 1024 / 1024} MB). " +
                                $"Maximum size is {MaxFileSize / 1024 / 1024} MB.";
                return false;
            }

            // Real format (magic bytes) vs extension (detects e.g. renamed .mp3)
            DetectedFormat detected = DetectFormat(fs);
            if (detected == DetectedFormat.Unknown)
            {
                errorMessage = "File content is not a supported image format (JPG, PNG, BMP) " +
                                "– the file may be corrupted or have a changed extension.";
                return false;
            }

            bool extMatches =
                ((ext == ".jpg" || ext == ".jpeg") && detected == DetectedFormat.Jpeg) ||
                (ext == ".png" && detected == DetectedFormat.Png) ||
                (ext == ".bmp" && detected == DetectedFormat.Bmp);

            if (!extMatches)
            {
                errorMessage = $"File extension ({ext}) does not match its actual format ({detected}).";
                return false;
            }

            // Dimensions and pixel count
            fs.Position = 0;
            int width, height;
            using (var headerOnly = Image.FromStream(fs, false, false))
            {
                width = headerOnly.Width;
                height = headerOnly.Height;
            }

            if (width <= 0 || height <= 0)
            {
                errorMessage = "Invalid image dimensions.";
                return false;
            }

            if (width > MaxWidth || height > MaxHeight)
            {
                errorMessage = $"Image dimensions are too large ({width}x{height}). " +
                                $"Maximum: {MaxWidth}x{MaxHeight}.";
                return false;
            }

            long pixels = (long)width * height;
            if (pixels > MaxPixels)
            {
                errorMessage = $"Image has too many pixels ({pixels:N0}). Maximum: {MaxPixels:N0}.";
                return false;
            }

            // Full data validation (detects corrupted / truncated files).
            // Done last, because it decodes everything – dimensions are already known to be safe.
            fs.Position = 0;

            using (var full = Image.FromStream(fs, false, true))
            {
                bool formatMatches =
                    (detected == DetectedFormat.Jpeg &&
                     full.RawFormat.Equals(ImageFormat.Jpeg)) ||

                    (detected == DetectedFormat.Png &&
                     full.RawFormat.Equals(ImageFormat.Png)) ||

                    (detected == DetectedFormat.Bmp &&
                     full.RawFormat.Equals(ImageFormat.Bmp));

                if (!formatMatches)
                {
                    errorMessage = "The decoded image format does not match the file signature.";
                    return false;
                }
            }

            fs.Position = 0; // ready for Load()
            return true;
        }

        /// <summary>
        /// Detects the image format based on the file stream's magic bytes.
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        private static DetectedFormat DetectFormat(Stream s)
        {
            byte[] header = new byte[8];
            s.Position = 0;

            int read = 0;

            while (read < header.Length)
            {
                int bytesRead = s.Read(
                    header, read, header.Length - read);

                if (bytesRead == 0)
                    break;

                read += bytesRead;
            }

            if (read >= PngSig.Length &&
                header.Take(PngSig.Length).SequenceEqual(PngSig))
                return DetectedFormat.Png;

            if (read >= JpegSig.Length &&
                header.Take(JpegSig.Length).SequenceEqual(JpegSig))
                return DetectedFormat.Jpeg;

            if (read >= BmpSig.Length &&
                header.Take(BmpSig.Length).SequenceEqual(BmpSig))
                return DetectedFormat.Bmp;

            return DetectedFormat.Unknown;
        }

        /// <summary>
        /// Maps exceptions thrown while opening / reading / decoding an image to user-friendly messages.
        /// Order matters: IOException subclasses must be checked before IOException itself.
        /// </summary>
        /// <param name="ex">The exception to describe.</param>
        /// <returns>The user-friendly error message.</returns>
        private static string DescribeException(Exception ex)
        {
            if (ex is FileNotFoundException)
                return "File doesn't exist or has been deleted.";
            if (ex is DirectoryNotFoundException)
                return "The file folder does not exist or has been deleted.";
            if (ex is UnauthorizedAccessException)
                return "No permission to read the file.";
            if (ex is PathTooLongException)
                return "The file path is too long.";
            if (ex is ArgumentException)   // Image.FromStream: non-image or corrupted data
                return "The file is corrupted or incomplete.";
            if (ex is OutOfMemoryException) // GDI+ uses this for unrecognized/corrupted images
                return "The file is corrupted, incomplete or too large to load.";
            if (ex is ExternalException)
                return "The file is corrupted or cannot be decoded.";
            if (ex is IOException)
                return $"Cannot read the file (it might be in use by another program): {ex.Message}";

            return $"Unexpected error while loading the image: {ex.Message}";
        }

        /// <summary>
        /// Loads an image from the provided file stream. The stream is NOT closed.
        /// </summary>
        /// <param name="fs"></param>
        /// <returns></returns>
        public Bitmap Load(FileStream fs)
        {
            fs.Position = 0;

            using (var picture = Image.FromStream(fs, false, false))
            {
                // Copy, so the result doesn't depend on the stream staying open
                Bitmap newImage = new Bitmap(picture);

                ImageLoaded?.Dispose();
                ImageLoaded = newImage;

                return ImageLoaded;
            }
        }
        /// <summary>
        /// Calculates the number of bytes per pixel based on the image's pixel format.
        /// </summary>
        /// <param name="pixelFormat"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        private int CalculatePixelFormatSize(PixelFormat pixelFormat)
        {
            switch (pixelFormat)
            {
                case PixelFormat.Format24bppRgb:
                    return 3;
                case PixelFormat.Format32bppArgb:
                case PixelFormat.Format32bppRgb:
                    return 4;
                default:
                    throw new NotSupportedException(
                        "Nieobsługiwany format obrazu.");
            }
        }

        /// <summary>
        /// Attempts to load an image from the specified file path, validating it first.
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="errorMessage"></param>
        /// <returns></returns>
        public bool TryLoad(string filePath, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(filePath))
            {
                errorMessage = "No file selected.";
                return false;
            }




            try
            {
                // Open errors (deleted file, no permissions, file in use) end up in the catch below
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (!IsImageValid(filePath, fs, out errorMessage))
                    {
                        return false;
                    }

                    Load(fs);

                    PixelFormatSize = CalculatePixelFormatSize(ImageLoaded.PixelFormat);
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = DescribeException(ex);
                return false;
            }
        }
    }
}
