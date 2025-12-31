using Microsoft.EntityFrameworkCore;
using SmartHealthMonitoringProject.Data;
using SmartHealthMonitoringProject.Models;

namespace SmartHealthMonitoringProject.Services;

public class HealthDataService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public HealthDataService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    // Lưu dữ liệu sức khỏe mới
    public async Task AddHealthDataAsync(HealthData data)
    {
        await using var context = _dbFactory.CreateDbContext();
        context.HealthData.Add(data);
        await context.SaveChangesAsync();
    }

    // Lưu cảnh báo té ngã
    public async Task AddFallAlertAsync(FallAlert alert)
    {
        await using var context = _dbFactory.CreateDbContext();
        context.FallAlerts.Add(alert);
        await context.SaveChangesAsync();
    }

    // Lấy dữ liệu gần nhất
    public async Task<HealthData?> GetLatestHealthDataAsync()
    {
        await using var context = _dbFactory.CreateDbContext();
        return await context.HealthData
            .OrderByDescending(h => h.Timestamp)
            .FirstOrDefaultAsync();
    }

    // Lấy danh sách cảnh báo chưa đọc
    public async Task<List<FallAlert>> GetUnreadAlertsAsync()
    {
        await using var context = _dbFactory.CreateDbContext();
        return await context.FallAlerts
            .Where(a => !a.IsRead)
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }

    // Đánh dấu đã đọc tất cả cảnh báo
    public async Task MarkAlertsAsReadAsync()
    {
        await using var context = _dbFactory.CreateDbContext();
        var alerts = await context.FallAlerts.Where(a => !a.IsRead).ToListAsync();
        alerts.ForEach(a => a.IsRead = true);
        await context.SaveChangesAsync();
    }

    // Lấy dữ liệu lịch sử (cho chart)
    public async Task<List<HealthData>> GetHistoryAsync(int hours = 24)
    {
        await using var context = _dbFactory.CreateDbContext();
        var cutoff = DateTime.UtcNow.AddHours(-hours);
        return await context.HealthData
            .Where(h => h.Timestamp >= cutoff)
            .OrderBy(h => h.Timestamp)
            .ToListAsync();
    }
    //Method Alert page
    public async Task<List<FallAlert>> GetFallAlertsAsync()
    {
        await using var context = _dbFactory.CreateDbContext();
        return await context.FallAlerts
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }
    public async Task MarkAlertAsReadAsync(int id)
    {
        await using var context = _dbFactory.CreateDbContext();
        var alert = await context.FallAlerts.FindAsync(id);
        if (alert != null && !alert.IsRead)
        {
            alert.IsRead = true;
            await context.SaveChangesAsync();
        }
    }
    public async Task MarkAllAlertsAsReadAsync()
    {
        await using var context = _dbFactory.CreateDbContext();
        var alerts = await context.FallAlerts.Where(a => !a.IsRead).ToListAsync();
        alerts.ForEach(a => a.IsRead = true);
        await context.SaveChangesAsync();
    }
}