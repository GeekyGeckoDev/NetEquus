using Microsoft.AspNetCore.Components.Authorization;
using UI.Authentication;
using UI.Clients;
using UI.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options =>
    {
        options.DetailedErrors = true;
    });
// Authentication & Authorization
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuthManager>();
builder.Services.AddScoped<CustomAuthStateProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(provider =>
    provider.GetRequiredService<CustomAuthStateProvider>());

builder.Services.AddSingleton<ITokenStore, TokenStore>();
builder.Services.AddTransient<AuthHeaderHandler>();

var authBase = builder.Configuration["Auth:AuthUrl"];
var userBase = builder.Configuration["User:UserUrl"];
var geneticsBase = builder.Configuration["Genetics:GeneDefinitionUrl"];
var horseBase = builder.Configuration["Horse:HorseUrl"];

builder.Services.AddHttpClient<AuthClient>(c =>
{
    c.BaseAddress = new Uri(authBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();

builder.Services.AddHttpClient<UserClient>(c =>
{
    c.BaseAddress = new Uri(userBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();

builder.Services.AddHttpClient<GeneDefinitionClient>(c =>
{
    c.BaseAddress = new Uri(geneticsBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();

builder.Services.AddHttpClient<HorseClient>(c =>
{
    c.BaseAddress = new Uri(horseBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();


app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
