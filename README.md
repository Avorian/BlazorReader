# Ursula

Medical voice dictation app built with Blazor Server and OpenAI Whisper.

Designed for medical providers who need precise, reliable transcription of clinical dictation directly from a mobile browser (iPhone Pro Max and all modern browsers).

## Features

- **Whisper-powered transcription** - Uses OpenAI's Whisper API with a comprehensive medical terminology prompt to maximize accuracy for clinical vocabulary (drug names, diagnoses, procedures, lab values, abbreviations)
- **Mobile-first UI** - Optimized for iPhone Pro Max with a large tap target, dark theme, and safe-area support
- **Session transcript management** - Accumulate dictation segments, copy individual entries or the full transcript, and review session history
- **Context-aware accuracy** - Feeds previous transcript segments back to Whisper so it maintains consistency for patient names, medications, and terminology across recordings
- **Browser audio capture** - Uses the MediaRecorder API with noise suppression and auto-gain; supports WebM/Opus (Chrome), MP4/AAC (Safari), and other formats

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- An [OpenAI API key](https://platform.openai.com/api-keys) with access to the Whisper API

## Getting Started

1. Clone the repository and navigate to the project:

   ```bash
   cd src/Ursula
   ```

2. Set your OpenAI API key using user secrets (recommended) or `appsettings.json`:

   ```bash
   dotnet user-secrets set "Whisper:ApiKey" "sk-your-key-here"
   ```

3. Run the app:

   ```bash
   dotnet run
   ```

4. Open `https://localhost:7221` on your iPhone or desktop browser.

## Project Structure

```
src/Ursula/
  Components/
    Layout/MainLayout.razor   - App shell with navigation
    Pages/Dictation.razor      - Main dictation recording page
    Pages/History.razor        - Full session transcript view
    App.razor                  - Root HTML document
    Routes.razor               - Router configuration
  Services/
    TranscriptionService.cs    - OpenAI Whisper API integration
    TranscriptStore.cs         - Per-session transcript storage
    WhisperOptions.cs          - Configuration model
  wwwroot/
    css/app.css                - Mobile-first dark theme styles
    js/audioRecorder.js        - Browser audio capture (JS interop)
  Program.cs                   - App startup and DI configuration
```

## Configuration

| Setting | Description | Default |
|---|---|---|
| `Whisper:ApiKey` | OpenAI API key | *(required)* |
| `Whisper:Model` | Whisper model name | `whisper-1` |
| `Whisper:MedicalPrompt` | Vocabulary hint sent to Whisper | Extensive medical terminology list |

## License

See [LICENSE.txt](LICENSE.txt).
