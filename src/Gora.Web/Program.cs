using Gora.Core.Services;
using Gora.Web;
using Gora.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<PackageCatalog>();
builder.Services.AddSingleton<PricingService>();
builder.Services.AddSingleton(builder.Configuration.GetSection("Brand").Get<BrandOptions>() ?? new BrandOptions());

builder.Services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(20) });
builder.Services.AddScoped<InquirySender>();

// Storage. To move to an API, replace the IBookingRepository registration.
builder.Services.AddScoped<IKeyValueStore, LocalStorageStore>();
builder.Services.AddScoped<IBookingRepository, JsonBookingRepository>();
builder.Services.AddScoped<PromoService>();
builder.Services.AddScoped<BookingService>();

await builder.Build().RunAsync();
