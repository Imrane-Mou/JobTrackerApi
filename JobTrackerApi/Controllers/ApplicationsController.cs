using JobTrackerApi.DTOs;
using JobTrackerApi.Models;
using JobTrackerApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTrackerApi.Controllers;

[ApiController]
[Authorize]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    private readonly ApplicationService _service;

    public ApplicationsController(ApplicationService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<ApplicationListItemDto>> Create(CreateApplicationDto dto)
    {
        var app = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = app.Id }, app.ToListItemDto());
    }

    [HttpGet]
    public async Task<ActionResult<List<ApplicationListItemDto>>> GetAll(
        [FromQuery] AppStatus? status, [FromQuery] string? company) =>
        Ok(await _service.GetAllAsync(status, company));

    // Registered before {id} so "needs-followup" isn't parsed as a Guid route param.
    [HttpGet("needs-followup")]
    public async Task<ActionResult<List<ApplicationListItemDto>>> GetNeedsFollowUp([FromQuery] int daysSilent = 30) =>
        Ok(await _service.GetNeedsFollowUpAsync(daysSilent));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApplicationDetailDto>> GetById(Guid id)
    {
        var app = await _service.GetByIdAsync(id);
        return app is null ? NotFound() : Ok(app);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ApplicationDetailDto>> UpdateStatus(Guid id, UpdateStatusDto dto)
    {
        var app = await _service.ChangeStatusAsync(id, dto.NewStatus);
        return app is null ? NotFound() : Ok(app);
    }

    [HttpPost("{id:guid}/contacts")]
    public async Task<ActionResult<ContactDto>> AddContact(Guid id, CreateContactDto dto)
    {
        var contact = await _service.AddContactAsync(id, dto);
        return contact is null ? NotFound() : Ok(contact);
    }

    [HttpGet("{id:guid}/contacts")]
    public async Task<ActionResult<List<ContactDto>>> GetContacts(Guid id) =>
        Ok(await _service.GetContactsAsync(id));

    [HttpPost("{id:guid}/documents")]
    public async Task<ActionResult<DocumentDto>> AddDocument(Guid id, CreateDocumentDto dto)
    {
        var doc = await _service.AddDocumentAsync(id, dto);
        return doc is null ? NotFound() : Ok(doc);
    }

    [HttpGet("{id:guid}/documents")]
    public async Task<ActionResult<List<DocumentDto>>> GetDocuments(Guid id) =>
        Ok(await _service.GetDocumentsAsync(id));

    [HttpGet("/api/stats")]
    public async Task<ActionResult<StatsDto>> GetStats() => Ok(await _service.GetStatsAsync());
}
