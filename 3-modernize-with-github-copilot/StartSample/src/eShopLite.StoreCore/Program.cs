using Azure.Monitor.OpenTelemetry.AspNetCore;
using eShopLite.StoreCore.Data;
using eShopLite.StoreCore.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure JSON console logging for cloud environments (Azure App Service / Container Apps)
builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
    options.UseUtcTimestamp = true;
    options.JsonWriterOptions = new System.Text.Json.JsonWriterOptions { Indented = false };
});

// Add OpenTelemetry with Azure Monitor (Application Insights)
var appInsightsConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
if (!string.IsNullOrEmpty(appInsightsConnectionString))
{
    builder.Services.AddOpenTelemetry()
        .UseAzureMonitor(options =>
        {
            options.ConnectionString = appInsightsConnectionString;
        });
}

builder.Services.AddHttpForwarder();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHealthChecks();

// Add Entity Framework Core with In-Memory database
builder.Services.AddDbContext<StoreDbContext>(options =>
    options.UseInMemoryDatabase("StoreDatabase"));

// Add domain services and DbContext
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IStoreLocationService, StoreLocationService>();
builder.Services.AddScoped<IStoreDbContext>(provider => provider.GetService<StoreDbContext>()!);

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
    context.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapDefaultControllerRoute();
app.MapHealthChecks("/health");

// Only set up the forwarder if ProxyTo is configured
var proxyTo = app.Configuration["ProxyTo"];
if (!string.IsNullOrEmpty(proxyTo))
{
    app.MapForwarder("/{**catch-all}", proxyTo).Add(static builder => ((RouteEndpointBuilder)builder).Order = int.MaxValue);
}

app.Run();
