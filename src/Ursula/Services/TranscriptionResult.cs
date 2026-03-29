namespace Ursula.Services;

public sealed class TranscriptionResult
{
    public required string Text { get; init; }
    public TimeSpan Duration { get; init; }
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
}
