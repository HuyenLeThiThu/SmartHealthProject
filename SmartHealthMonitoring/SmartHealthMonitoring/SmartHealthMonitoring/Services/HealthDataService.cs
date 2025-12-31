using SmartHealthMonitoring.Models;

namespace SmartHealthMonitoring.Services;

public class HealthDataService
{
    private readonly List<HealthRecord> _records = new();

    public HealthDataService()
    {
        for (int i = 0; i < 10; i++)
        {
            _records.Add(new HealthRecord
            {
                Timestamp = DateTime.Now.AddMinutes(-i * 10),
                HeartRate = 70 + i,
                SpO2 = 96,
                Temperature = 36.5 + i * 0.05,
                FallDetected = false
            });
        }
    }

    public List<HealthRecord> GetRecords() => _records;
}

