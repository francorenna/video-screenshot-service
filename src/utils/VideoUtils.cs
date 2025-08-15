using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace VideoScreenshotService.Utils
{
    public static class VideoUtils
    {
        public static Bitmap CaptureFrame(string videoPath, TimeSpan timestamp)
        {
            // Implement logic to capture a frame from the video at the specified timestamp
            // This is a placeholder for actual video processing logic
            throw new NotImplementedException("Frame capture logic needs to be implemented.");
        }

        public static void SaveImage(Bitmap image, string outputPath, string format)
        {
            ImageFormat imageFormat;

            switch (format.ToLower())
            {
                case "jpg":
                case "jpeg":
                    imageFormat = ImageFormat.Jpeg;
                    break;
                case "png":
                    imageFormat = ImageFormat.Png;
                    break;
                default:
                    throw new ArgumentException("Unsupported image format. Use 'jpg' or 'png'.");
            }

            image.Save(outputPath, imageFormat);
        }
    }
}