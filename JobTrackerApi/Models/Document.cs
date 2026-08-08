namespace JobTrackerApi.Models;

public enum DocumentType { CV, CoverLetter }

public class Document
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DocumentType Type { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? Version { get; set; }

    public Guid ApplicationId { get; set; }
    public JobApplication? Application { get; set; }
}
