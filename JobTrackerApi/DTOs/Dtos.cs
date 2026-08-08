using JobTrackerApi.Models;

namespace JobTrackerApi.DTOs;

public record CreateApplicationDto(
    string CompanyName, string PositionTitle, DateOnly DateApplied,
    string? Location, string? JobUrl, string? Notes);

public record UpdateStatusDto(AppStatus NewStatus);

public record ApplicationListItemDto(
    Guid Id, string CompanyName, string PositionTitle,
    DateOnly DateApplied, AppStatus Status, string? Location);

public record StatusHistoryDto(AppStatus OldStatus, AppStatus NewStatus, DateTime ChangedAt);

public record ContactDto(Guid Id, string Name, string? Email, string? Role);

public record ApplicationDetailDto(
    Guid Id, string CompanyName, string PositionTitle, DateOnly DateApplied,
    AppStatus Status, string? Location, string? JobUrl, string? Notes,
    List<ContactDto> Contacts, List<StatusHistoryDto> StatusHistory);

public record CreateContactDto(string Name, string? Email, string? Role);

public record CreateDocumentDto(DocumentType Type, string FileName, string? Version);

public record DocumentDto(Guid Id, DocumentType Type, string FileName, string? Version);

public record LoginDto(string Username, string Password);

public record LoginResponseDto(string Token, DateTime ExpiresAt);

public record StatusCountDto(AppStatus Status, int Count);

public record StatsDto(int Total, List<StatusCountDto> ByStatus, int NeedsFollowUpCount);

public static class MappingExtensions
{
    public static ApplicationListItemDto ToListItemDto(this JobApplication a) =>
        new(a.Id, a.CompanyName, a.PositionTitle, a.DateApplied, a.Status, a.Location);

    public static ApplicationDetailDto ToDetailDto(this JobApplication a) => new(
        a.Id, a.CompanyName, a.PositionTitle, a.DateApplied, a.Status, a.Location, a.JobUrl, a.Notes,
        a.Contacts.Select(c => new ContactDto(c.Id, c.Name, c.Email, c.Role)).ToList(),
        a.StatusHistories.OrderBy(h => h.ChangedAt)
            .Select(h => new StatusHistoryDto(h.OldStatus, h.NewStatus, h.ChangedAt)).ToList());

    public static ContactDto ToDto(this Contact c) => new(c.Id, c.Name, c.Email, c.Role);

    public static DocumentDto ToDto(this Document d) => new(d.Id, d.Type, d.FileName, d.Version);
}
