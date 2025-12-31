using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using SmartHealthMonitoringProject.Components;
using SmartHealthMonitoringProject.Data;
using SmartHealthMonitoringProject.Services;

var builder = WebApplication.CreateBuilder(args);

// DATABASE
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=healthmonitoring.db"));

// SERVICES
builder.Services.AddScoped<HealthDataService>();
builder.Services.AddScoped<MqttService>(); // Scoped

// MUD BLAZOR
builder.Services.AddMudServices();

// RAZOR COMPONENTS
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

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