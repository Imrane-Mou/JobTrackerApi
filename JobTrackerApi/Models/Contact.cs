namespace JobTrackerApi.Models;

public class Contact
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Role { get; set; }

    public Guid ApplicationId { get; set; }
    public JobApplication? Application { get; set; }
}
