namespace Ursula.Services;

/// <summary>
/// Per-session in-memory store for transcript entries.
/// Scoped lifetime means each SignalR circuit (user session) gets its own store.
/// </summary>
public sealed class TranscriptStore
{
    private readonly List<TranscriptEntry> _entries = [];

    public IReadOnlyList<TranscriptEntry> Entries => _entries.AsReadOnly();

    public void Add(TranscriptionResult result)
    {
        _entries.Add(new TranscriptEntry
        {
            Id = Guid.NewGuid(),
            Text = result.Text,
            AudioDuration = result.Duration,
            CreatedAt = result.Timestamp,
        });
    }

    public void Remove(Guid id) => _entries.RemoveAll(e => e.Id == id);

    public string GetFullTranscript() =>
        string.Join(Environment.NewLine + Environment.NewLine, _entries.Select(e => e.Text));

    public void Clear() => _entries.Clear();
}

public sealed class TranscriptEntry
{
    public Guid Id { get; init; }
    public required string Text { get; init; }
    public TimeSpan AudioDuration { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
