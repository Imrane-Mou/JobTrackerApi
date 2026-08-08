namespace JobTrackerApi.Models;

public class JobApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string CompanyName { get; set; } = string.Empty;
    public string PositionTitle { get; set; } = string.Empty;
    public DateOnly DateApplied { get; set; }
    public AppStatus Status { get; set; } = AppStatus.Submitted;
    public string? Location { get; set; }
    public string? JobUrl { get; set; }
    public string? Notes { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<Contact> Contacts { get; set; } = new();
    public List<Document> Documents { get; set; } = new();
    public List<StatusHistory> StatusHistories { get; set; } = new();
}
