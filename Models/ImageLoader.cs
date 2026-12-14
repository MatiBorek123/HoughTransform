using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace HoughTransform.Models
{
    public class ImageLoader
    {
        // Constants for validation 
        private const long MaxFileSize = 50L * 1024 * 1024; // 50 MB
        private const int maxWidth = 8192; // Maximum width in pixels
        private const int maxHeight = 8192; // Maximum height in pixels
        private const long maxPixels = 25000000L; // Maximum total pixels (width * height)

        private static readonly byte[] JpegSig = { 0xFF, 0xD8, 0xFF };
        private static readonly byte[] PngSig = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        private static readonly byte[] BmpSig = { 0x42, 0x4D }; // "BM"

        private enum DetectedFormat { Unknown, Jpeg, Png, Bmp }

        public bool validateImage(string filePath, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Is the file path null or empty?
            if (string.IsNullOrWhiteSpace(filePath))
            {
                errorMessage = "No file selected.";
                return false;
            }

            // Extension (preliminary filter – this is NOT yet proof of the format)
            string ext = Path.GetExtension(filePath)?.ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp")
            {
                errorMessage = "Unsupported file format. Allowed: JPG, JPEG, PNG, BMP.";
                return false;
            }

            try
            {
                // Check if the file exists and can be opened
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    // Empty file check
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

                    // Format detection based on file signature (magic numbers)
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

                    fs.Position = 0;

                    // Dimensions – first only the header (without validating pixel data)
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

                    if (width > maxWidth || height > maxHeight)
                    {
                        errorMessage = $"Image dimensions are too large ({width}x{height}). " +
                                       $"Maximum: {maxWidth}x{maxHeight}.";
                        return false;
                    }

                    if ((long)width * height > maxPixels)
                    {
                        errorMessage = $"Image has too many pixels ({(long)width * height:N0}). " +
                                       $"Maximum: {maxPixels:N0}.";
                        return false;
                    }

                    // Full data validation (detects corrupted / truncated files).
                    // Executed at the end, as it decodes the entire file – but we already know the dimensions are safe.
                    fs.Position = 0;
                    using (var full = Image.FromStream(fs, false, true))
                    {
                        // single call with validateImageData = true throws an exception for invalid data
                    }
                }

                return true;
            }
            catch (FileNotFoundException)
            {
                errorMessage = "File doesn't exist or has been deleted.";
            }
            catch (DirectoryNotFoundException)
            {
                errorMessage = "The file folder does not exist or has been deleted.";
            }
            catch (UnauthorizedAccessException)
            {
                errorMessage = "No permission to read the file.";
            }
            catch (PathTooLongException)
            {
                errorMessage = "The file path is too long.";
            }
            catch (ArgumentException)   // Image.FromStream for a non-image file or corrupted image
            {
                errorMessage = "The file is corrupted or incomplete.";
            }
            catch (OutOfMemoryException) // GDI+ throws this for unrecognized/corrupted images
            {
                errorMessage = "The file is corrupted, incomplete or too large to load.";
            }
            catch (ExternalException)
            {
                errorMessage = "The file is corrupted or cannot be decoded.";
            }
            catch (IOException ex)
            {
                errorMessage = $"Cannot read the file (it might be in use by another program): {ex.Message}";
            }

            return false;
        }

        private static DetectedFormat DetectFormat(Stream s)
        {
            byte[] header = new byte[8];
            s.Position = 0;
            int read = s.Read(header, 0, header.Length);

            if (read >= PngSig.Length && header.Take(PngSig.Length).SequenceEqual(PngSig))
                return DetectedFormat.Png;
            if (read >= JpegSig.Length && header.Take(JpegSig.Length).SequenceEqual(JpegSig))
                return DetectedFormat.Jpeg;
            if (read >= BmpSig.Length && header.Take(BmpSig.Length).SequenceEqual(BmpSig))
                return DetectedFormat.Bmp;

            return DetectedFormat.Unknown;
        }

        public Bitmap Load(string filePath)
        {
            string errorMessage = "";

            if(!validateImage(filePath, out errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // Load the image
            using (var image = Image.FromFile(filePath))
            {
                // Return a copy of the image as a Bitmap
                return new Bitmap(image);
            }
        }
    }
}
