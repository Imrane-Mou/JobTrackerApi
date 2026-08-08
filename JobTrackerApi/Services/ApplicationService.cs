using JobTrackerApi.Data;
using JobTrackerApi.DTOs;
using JobTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTrackerApi.Services;

public class ApplicationService
{
    private readonly AppDbContext _db;

    public ApplicationService(AppDbContext db) => _db = db;

    public async Task<List<ApplicationListItemDto>> GetAllAsync(AppStatus? status, string? company)
    {
        var query = _db.Applications.AsNoTracking().AsQueryable();

        if (status is not null)
            query = query.Where(a => a.Status == status);
        if (!string.IsNullOrWhiteSpace(company))
            query = query.Where(a => EF.Functions.ILike(a.CompanyName, $"%{company}%"));

        var apps = await query.OrderByDescending(a => a.DateApplied).ToListAsync();
        return apps.Select(a => a.ToListItemDto()).ToList();
    }

    public async Task<ApplicationDetailDto?> GetByIdAsync(Guid id)
    {
        var app = await _db.Applications.AsNoTracking()
            .Include(a => a.Contacts)
            .Include(a => a.StatusHistories)
            .FirstOrDefaultAsync(a => a.Id == id);

        return app?.ToDetailDto();
    }

    public async Task<JobApplication> CreateAsync(CreateApplicationDto dto)
    {
        var app = new JobApplication
        {
            CompanyName = dto.CompanyName,
            PositionTitle = dto.PositionTitle,
            DateApplied = dto.DateApplied,
            Location = dto.Location,
            JobUrl = dto.JobUrl,
            Notes = dto.Notes,
            Status = AppStatus.Submitted
        };

        // Seed the initial status so the history is complete from creation, not just from the first PATCH.
        app.StatusHistories.Add(new StatusHistory
        {
            ApplicationId = app.Id,
            OldStatus = AppStatus.Submitted,
            NewStatus = AppStatus.Submitted
        });

        _db.Applications.Add(app);
        await _db.SaveChangesAsync();
        return app;
    }

    /// <summary>
    /// Changes status and logs the transition. Returns null if the application doesn't exist.
    /// Any status is reachable from any other — Rejected in particular can happen from any stage,
    /// not just after an interview, so this doesn't enforce a strict transition graph.
    /// </summary>
    public async Task<ApplicationDetailDto?> ChangeStatusAsync(Guid id, AppStatus newStatus)
    {
        var app = await _db.Applications
            .Include(a => a.Contacts).Include(a => a.StatusHistories)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (app is null) return null;

        if (app.Status != newStatus)
        {
            app.StatusHistories.Add(new StatusHistory
            {
                ApplicationId = app.Id,
                OldStatus = app.Status,
                NewStatus = newStatus
            });
            app.Status = newStatus;
            app.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        return app.ToDetailDto();
    }

    /// <summary>Applications applied more than daysSilent days ago that aren't Rejected/OfferReceived yet.</summary>
    public async Task<List<ApplicationListItemDto>> GetNeedsFollowUpAsync(int daysSilent = 30)
    {
        var cutoff = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-daysSilent));

        var apps = await _db.Applications.AsNoTracking()
            .Where(a => a.DateApplied < cutoff
                     && a.Status != AppStatus.Rejected
                     && a.Status != AppStatus.OfferReceived)
            .OrderBy(a => a.DateApplied)
            .ToListAsync();

        return apps.Select(a => a.ToListItemDto()).ToList();
    }

    public async Task<StatsDto> GetStatsAsync()
    {
        var total = await _db.Applications.CountAsync();

        var byStatus = await _db.Applications
            .GroupBy(a => a.Status)
            .Select(g => new StatusCountDto(g.Key, g.Count()))
            .ToListAsync();

        var followUpCount = (await GetNeedsFollowUpAsync()).Count;

        return new StatsDto(total, byStatus, followUpCount);
    }

    // ---- Contacts / Documents: simple enough to live here rather than in their own services ----

    public async Task<ContactDto?> AddContactAsync(Guid applicationId, CreateContactDto dto)
    {
        if (!await _db.Applications.AnyAsync(a => a.Id == applicationId)) return null;

        var contact = new Contact { Name = dto.Name, Email = dto.Email, Role = dto.Role, ApplicationId = applicationId };
        _db.Contacts.Add(contact);
        await _db.SaveChangesAsync();
        return contact.ToDto();
    }

    public async Task<List<ContactDto>> GetContactsAsync(Guid applicationId) =>
        (await _db.Contacts.AsNoTracking().Where(c => c.ApplicationId == applicationId).ToListAsync())
            .Select(c => c.ToDto()).ToList();

    public async Task<DocumentDto?> AddDocumentAsync(Guid applicationId, CreateDocumentDto dto)
    {
        if (!await _db.Applications.AnyAsync(a => a.Id == applicationId)) return null;

        var doc = new Document { Type = dto.Type, FileName = dto.FileName, Version = dto.Version, ApplicationId = applicationId };
        _db.Documents.Add(doc);
        await _db.SaveChangesAsync();
        return doc.ToDto();
    }

    public async Task<List<DocumentDto>> GetDocumentsAsync(Guid applicationId) =>
        (await _db.Documents.AsNoTracking().Where(d => d.ApplicationId == applicationId).ToListAsync())
            .Select(d => d.ToDto()).ToList();
}
