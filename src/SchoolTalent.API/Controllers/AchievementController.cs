using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolTalent.API.DTOs;
using SchoolTalent.Application.Interfaces.Repositories;
using SchoolTalent.Application.Interfaces.Services;
using SchoolTalent.Domain.Entities;

namespace SchoolTalent.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AchievementController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _fileStorageService;

    public AchievementController(IUnitOfWork uow, IMapper mapper, IFileStorageService fileStorageService)
    {
        _uow = uow;
        _mapper = mapper;
        _fileStorageService = fileStorageService;
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<AchievementResponse>>> GetByStudent(int studentId, CancellationToken ct)
    {
        var data = await _uow.Achievements.GetByStudentIdAsync(studentId, ct);
        return Ok(_mapper.Map<IEnumerable<AchievementResponse>>(data));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AchievementResponse>> GetById(int id, CancellationToken ct)
    {
        var entity = await _uow.Achievements.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();
        return Ok(_mapper.Map<AchievementResponse>(entity));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<AchievementResponse>> Create([FromBody] AchievementCreateRequest request, CancellationToken ct)
    {
        var entity = _mapper.Map<Achievement>(request);
        await _uow.Achievements.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.AchievementId }, _mapper.Map<AchievementResponse>(entity));
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<AchievementResponse>> Update(int id, [FromBody] AchievementUpdateRequest request, CancellationToken ct)
    {
        var entity = await _uow.Achievements.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(request, entity);
        _uow.Achievements.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return Ok(_mapper.Map<AchievementResponse>(entity));
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _uow.Achievements.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();

        _uow.Achievements.Remove(entity);
        await _uow.SaveChangesAsync(ct);
        return NoContent();
    }

    [Authorize]
    [HttpPost("upload-certificate")]
    [RequestSizeLimit(50_000_000)]
    public async Task<ActionResult<object>> UploadCertificate(IFormFile file, CancellationToken ct)
    {
        var path = await _fileStorageService.SaveAsync(file, "certificates", ct);
        return Ok(new { url = "/" + path });
    }
}

