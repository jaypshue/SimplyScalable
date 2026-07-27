using System;

namespace SimplyScalable.Core.Models;

public class SessionStatus
{
    public string? State { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
}
