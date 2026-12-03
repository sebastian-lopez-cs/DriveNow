using DriveNow.Components;
using DriveNow.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<AuthService>();

builder.Services.AddHttpClient<CarService>(ConfigureApiClient);
builder.Services.AddHttpClient<BookingService>(ConfigureApiClient);
builder.Services.AddHttpClient<LocationService>(ConfigureApiClient);

static void ConfigureApiClient(HttpClient client)
{
    client.BaseAddress = new Uri("https://egolance.com/api/");
    client.Timeout = TimeSpan.FromSeconds(20);
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
