using System.ComponentModel.DataAnnotations;

namespace SmartHealthMonitoringProject.Models;

public class HealthData
{
    [Key]
    public int Id { get; set; }

    public int HeartRate { get; set; }           
    public int SpO2 { get; set; }                
    public double Temperature { get; set; }      

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public string DeviceId { get; set; } = "PATIENT-01"; // Có thể mở rộng cho nhiều bệnh nhân sau
}