using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using FitLifeFrontend;
using FitLifeFrontend.Clients;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

Uri GetServiceUri(string key) =>
    new(builder.Configuration[$"ServiceEndpoints:{key}"]
        ?? throw new InvalidOperationException($"Mangler ServiceEndpoints:{key} i appsettings.json"));

builder.Services.AddHttpClient<IAuthClient, AuthClient>(c => c.BaseAddress = GetServiceUri("AuthService"));
builder.Services.AddHttpClient<IMemberClient, MemberClient>(c => c.BaseAddress = GetServiceUri("MemberService"));
builder.Services.AddHttpClient<IClassClient, ClassClient>(c => c.BaseAddress = GetServiceUri("ClassService"));
builder.Services.AddHttpClient<IBookingClient, BookingClient>(c => c.BaseAddress = GetServiceUri("BookingService"));

await builder.Build().RunAsync();