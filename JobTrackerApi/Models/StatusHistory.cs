namespace JobTrackerApi.Models;

public class StatusHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ApplicationId { get; set; }
    public JobApplication? Application { get; set; }

    public AppStatus OldStatus { get; set; }
    public AppStatus NewStatus { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
