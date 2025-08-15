using VideoScreenshotService.Models;
using System.Diagnostics;
using System.IO;

public class ScreenshotService
{
    public byte[] CaptureScreenshot(ScreenshotRequest request)
    {
        // Validaciones básicas
        if (string.IsNullOrWhiteSpace(request.Url))
            throw new ArgumentException("La URL no puede estar vacía.");
        if (request.Time < 0)
            throw new ArgumentException("El tiempo no puede ser negativo.");
        if (string.IsNullOrWhiteSpace(request.Format) || 
            (request.Format.ToLower() != "png" && request.Format.ToLower() != "jpg" && request.Format.ToLower() != "jpeg"))
            throw new ArgumentException("Formato no soportado. Usa 'png' o 'jpg'.");

        var tempFile = Path.GetTempFileName();
        var outputFile = Path.ChangeExtension(tempFile, request.Format);

        try
        {
            var args = $"-ss {request.Time} -i \"{request.Url}\" -frames:v 1 -q:v 2 \"{outputFile}\" -y";

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            string stdError = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
                throw new Exception($"FFmpeg falló: {stdError}");

            if (File.Exists(outputFile))
            {
                var bytes = File.ReadAllBytes(outputFile);
                return bytes;
            }
            else
            {
                throw new Exception("No se generó el archivo de imagen de salida.");
            }
        }
        finally
        {
            if (File.Exists(outputFile)) File.Delete(outputFile);
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }
}