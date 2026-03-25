using Forum.Ui.Components;
using Forum.Ui.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<ITokenStore, TokenStore>();
builder.Services.AddScoped<IUiStatus, UiStatus>();
builder.Services.AddTransient<JwtMessageHandler>();
builder.Services.AddHttpClient("api", client =>
    {
        client.BaseAddress = new Uri("https://localhost:7058");
    })
    .AddHttpMessageHandler<JwtMessageHandler>();
builder.Services.AddScoped(a =>
    a.GetRequiredService<IHttpClientFactory>().CreateClient("api"));
builder.Services.AddScoped<ForumApiClient>();
builder.Services.AddScoped<AuthStateService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.Run();