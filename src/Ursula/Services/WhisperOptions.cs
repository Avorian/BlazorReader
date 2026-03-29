namespace Ursula.Services;

public sealed class WhisperOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "whisper-1";
    public string MedicalPrompt { get; set; } = string.Empty;
}
