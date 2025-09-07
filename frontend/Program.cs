using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using FocusNest;
using Blazored.LocalStorage;
using FocusNest.Components.Services;
using FocusNest.Components.Pages.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddBlazoredLocalStorage();

// Configure HTTP clients
builder.Services.AddScoped<HttpClient>(sp => new HttpClient { BaseAddress = new Uri("http://localhost:3002/") });
builder.Services.AddScoped<AuthenticatedHttpClient>(sp => 
{
    var httpClient = new AuthenticatedHttpClient(sp.GetRequiredService<ILocalStorageService>());
    httpClient.BaseAddress = new Uri("http://localhost:3002/");
    return httpClient;
});

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IFlashCardService, FlashCardService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<PomodoroService>();
builder.Services.AddScoped<MusicService>();
builder.Services.AddScoped<NoteService>();
builder.Services.AddScoped<ThemeService>();

Console.WriteLine("Starting FocusNest application...");

var host = builder.Build();
await host.RunAsync();
