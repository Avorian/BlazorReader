using Ursula.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.Configure<WhisperOptions>(
    builder.Configuration.GetSection("Whisper"));
builder.Services.AddSingleton<TranscriptionService>();
builder.Services.AddScoped<TranscriptStore>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<Ursula.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
