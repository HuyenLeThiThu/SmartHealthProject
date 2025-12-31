using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;
using MudBlazor;
using SmartHealthMonitoringProject.Models;
using SmartHealthMonitoringProject.Services;
using System.Text.Json;

namespace SmartHealthMonitoringProject.Services;

public class MqttService : IAsyncDisposable
{
    private readonly IMqttClient _mqttClient;
    private readonly IMqttClientOptions _options;  
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MqttService> _logger;
    private readonly ISnackbar _snackbar;
    private readonly IJSRuntime _js;

    public event Action<HealthData>? OnHealthDataReceived;
    public event Action<FallAlert>? OnFallAlertReceived;

    public MqttService(IServiceScopeFactory scopeFactory, ILogger<MqttService> logger, ISnackbar snackbar, IJSRuntime js)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _snackbar = snackbar;
        _js = js;

        var factory = new MqttFactory();
        _mqttClient = factory.CreateMqttClient();

        var optionsBuilder = new MqttClientOptionsBuilder()
            .WithTcpServer("32a55bfb803645d8afc8ec2fad72eee5.s1.eu.hivemq.cloud", 8883)
            .WithCredentials("HuyenLe", "123456789")
            .WithTls()
            .WithCleanSession()
            .WithClientId("Blazor_" + Guid.NewGuid().ToString("N")[..8]);

        _options = optionsBuilder.Build();
    }

    public async Task StartAsync()
    {
        try
        {
            await _mqttClient.ConnectAsync(_options);

            _logger.LogInformation("MQTT Connected to HiveMQ");

            await _mqttClient.SubscribeAsync(new TopicFilterBuilder().WithTopic("smarthealth/data").Build());
            await _mqttClient.SubscribeAsync(new TopicFilterBuilder().WithTopic("smarthealth/fall").Build());

            _mqttClient.UseApplicationMessageReceivedHandler(HandleMessageAsync);

            _logger.LogInformation("Subscribed to topics");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MQTT connection failed");
        }
    }

    private async Task HandleMessageAsync(MqttApplicationMessageReceivedEventArgs e)
    {
        var topic = e.ApplicationMessage.Topic;
        var payload = System.Text.Encoding.UTF8.GetString(e.ApplicationMessage.Payload);

        _logger.LogInformation("Received [{Topic}]: {Payload}", topic, payload);

        using var scope = _scopeFactory.CreateScope();
        var healthService = scope.ServiceProvider.GetRequiredService<HealthDataService>();

        try
        {
            var jsonDoc = JsonDocument.Parse(payload);
            var root = jsonDoc.RootElement;

            if (topic == "smarthealth/data")
            {
                var bpm = root.GetProperty("BPM").GetInt32();
                var spo2 = root.TryGetProperty("SpO2", out var spo2Element) ? spo2Element.GetInt32() : 98;

                var healthData = new HealthData
                {
                    HeartRate = bpm,
                    SpO2 = spo2,
                    Temperature = 36.6,
                    Timestamp = DateTime.UtcNow
                };

                await healthService.AddHealthDataAsync(healthData);
                OnHealthDataReceived?.Invoke(healthData);
            }
            else if (topic == "smarthealth/fall")
            {
                var fallAlert = new FallAlert
                {
                    Message = "FALL DETECTED!",
                    Timestamp = DateTime.UtcNow
                };

                await healthService.AddFallAlertAsync(fallAlert);
                OnFallAlertReceived?.Invoke(fallAlert);

                _snackbar.Configuration.PositionClass = Defaults.Classes.Position.TopCenter;
                _snackbar.Configuration.RequireInteraction = true;
                _snackbar.Configuration.VisibleStateDuration = 15000;

                _snackbar.Add("FALL DETECTED!!! Please check the patient immediately!", Severity.Error, config =>
                {
                    config.Icon = Icons.Material.Filled.WarningAmber;
                    config.ShowCloseIcon = true;
                });

                await _js.InvokeVoidAsync("eval", "new Audio('https://www.soundjay.com/misc/sounds/bell-ringing-05.mp3').play()");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Parse MQTT message failed");
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_mqttClient.IsConnected)
            await _mqttClient.DisconnectAsync();

        _mqttClient.Dispose();
    }
}