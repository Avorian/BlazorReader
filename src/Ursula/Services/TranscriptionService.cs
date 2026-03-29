using Microsoft.Extensions.Options;
using OpenAI.Audio;

namespace Ursula.Services;

public sealed class TranscriptionService
{
    private readonly WhisperOptions _options;
    private readonly ILogger<TranscriptionService> _logger;

    public TranscriptionService(
        IOptions<WhisperOptions> options,
        ILogger<TranscriptionService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// Transcribes audio bytes using OpenAI Whisper with medical terminology prompting.
    /// </summary>
    public async Task<TranscriptionResult> TranscribeAsync(
        byte[] audioData,
        string fileName = "recording.webm",
        string? additionalContext = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
            throw new InvalidOperationException(
                "OpenAI API key is not configured. Set Whisper:ApiKey in appsettings.json or user secrets.");

        var client = new AudioClient(_options.Model, _options.ApiKey);

        // Build the medical context prompt. Whisper uses this to bias recognition
        // toward domain-specific vocabulary, dramatically improving accuracy for
        // medical terminology.
        var prompt = _options.MedicalPrompt;
        if (!string.IsNullOrWhiteSpace(additionalContext))
            prompt = $"{prompt} {additionalContext}";

        var options = new AudioTranscriptionOptions
        {
            Prompt = prompt,
            Language = "en",
            TimestampGranularities = AudioTimestampGranularities.Segment,
        };

        _logger.LogInformation("Sending {Bytes} bytes to Whisper for transcription", audioData.Length);

        var stream = new MemoryStream(audioData);
        var result = await client.TranscribeAudioAsync(stream, fileName, options, cancellationToken);

        var transcription = result.Value;
        var duration = transcription.Duration ?? TimeSpan.Zero;

        _logger.LogInformation("Transcription complete: {Length} chars, {Duration}s audio",
            transcription.Text.Length, duration.TotalSeconds);

        return new TranscriptionResult
        {
            Text = transcription.Text,
            Duration = duration,
        };
    }
}
