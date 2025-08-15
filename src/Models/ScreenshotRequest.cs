namespace VideoScreenshotService.Models
{
    public class ScreenshotRequest
    {
        public required string Url { get; set; }
        public double Time { get; set; }
        public string Format { get; set; } = "png";
    }
}