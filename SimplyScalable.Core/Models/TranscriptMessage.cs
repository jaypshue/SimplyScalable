namespace SimplyScalable.Core.Models;

public class TranscriptMessage
{
    public DateTimeOffset? Timestamp { get; set; }

    public string? Speaker { get; set; }

    public string? Text { get; set; }
}
