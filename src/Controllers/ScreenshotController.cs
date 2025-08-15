using Microsoft.AspNetCore.Mvc;
using VideoScreenshotService.Models;

[ApiController]
[Route("[controller]")]
public class ScreenshotController : ControllerBase
{
    private readonly ScreenshotService _screenshotService;

    public ScreenshotController(ScreenshotService screenshotService)
    {
        _screenshotService = screenshotService;
    }

    [HttpPost]
    public IActionResult Capture([FromBody] ScreenshotRequest request)
    {
        try
        {
            var imageBytes = _screenshotService.CaptureScreenshot(request);

            if (imageBytes == null)
                return StatusCode(500, "No se pudo generar la captura.");

            
            string mime = request.Format.ToLower() == "jpg" || request.Format.ToLower() == "jpeg"
                ? "image/jpeg"
                : "image/png";

            return File(imageBytes, mime);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }
}