using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using FitLifeFrontend;
using FitLifeFrontend.Auth;
using FitLifeFrontend.Clients;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddAuthorizationCore();
builder.Services.AddSingleton<TokenStore>();
builder.Services.AddHttpClient("AdminApi").AddHttpMessageHandler<BearerTokenHandler>();
builder.Services.AddTransient<BearerTokenHandler>();
builder.Services.AddScoped<FitLifeAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<FitLifeAuthStateProvider>());

Uri GetServiceUri(string key) =>
    new(builder.Configuration[$"ServiceEndpoints:{key}"]
        ?? throw new InvalidOperationException($"Mangler ServiceEndpoints:{key} i appsettings.json"));

builder.Services.AddHttpClient<IAuthClient, AuthClient>(c => c.BaseAddress = GetServiceUri("AuthService"))
    .AddHttpMessageHandler<BearerTokenHandler>();

builder.Services.AddHttpClient<IMemberClient, MemberClient>(c => c.BaseAddress = GetServiceUri("MemberService"))
    .AddHttpMessageHandler<BearerTokenHandler>();

builder.Services.AddHttpClient<IClassClient, ClassClient>(c => c.BaseAddress = GetServiceUri("ClassService"))
    .AddHttpMessageHandler<BearerTokenHandler>();

builder.Services.AddHttpClient<IBookingClient, BookingClient>(c => c.BaseAddress = GetServiceUri("BookingService"))
    .AddHttpMessageHandler<BearerTokenHandler>();

await builder.Build().RunAsync();
