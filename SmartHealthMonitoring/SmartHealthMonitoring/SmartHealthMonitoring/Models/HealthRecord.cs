namespace SmartHealthMonitoring.Models;

public class HealthRecord
{
    public DateTime Timestamp { get; set; }
    public double Temperature { get; set; }
    public int HeartRate { get; set; }
    public int SpO2 { get; set; }
    public bool FallDetected { get; set; } 
}
