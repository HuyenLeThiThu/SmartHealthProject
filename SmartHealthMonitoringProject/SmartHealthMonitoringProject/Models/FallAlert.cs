using System.ComponentModel.DataAnnotations;

namespace SmartHealthMonitoringProject.Models;

public class FallAlert
{
    [Key]
    public int Id { get; set; }

    public string Message { get; set; } = "FALL DETECTED!";

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public bool IsRead { get; set; } = false; // Đã đọc cảnh báo chưa

    public string DeviceId { get; set; } = "PATIENT-01";
}