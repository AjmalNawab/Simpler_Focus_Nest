using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using FocusNest;
using Blazored.LocalStorage;
using FocusNest.Components.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IFlashCardService, FlashCardService>();

// Configure HTTP client to point to the backend
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:3002/") });

Console.WriteLine("Starting FocusNest application...");

var host = builder.Build();
await host.RunAsync();
