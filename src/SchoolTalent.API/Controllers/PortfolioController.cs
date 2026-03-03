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
public sealed class PortfolioController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _fileStorageService;

    public PortfolioController(IUnitOfWork uow, IMapper mapper, IFileStorageService fileStorageService)
    {
        _uow = uow;
        _mapper = mapper;
        _fileStorageService = fileStorageService;
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<PortfolioResponse>>> GetByStudent(int studentId, CancellationToken ct)
    {
        var data = await _uow.Portfolio.GetByStudentIdAsync(studentId, ct);
        return Ok(_mapper.Map<IEnumerable<PortfolioResponse>>(data));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PortfolioResponse>> GetById(int id, CancellationToken ct)
    {
        var entity = await _uow.Portfolio.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();
        return Ok(_mapper.Map<PortfolioResponse>(entity));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<PortfolioResponse>> Create([FromBody] PortfolioCreateRequest request, CancellationToken ct)
    {
        var entity = _mapper.Map<PortfolioItem>(request);
        entity.UploadedAt = DateTime.UtcNow;
        await _uow.Portfolio.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.PortfolioId }, _mapper.Map<PortfolioResponse>(entity));
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<PortfolioResponse>> Update(int id, [FromBody] PortfolioUpdateRequest request, CancellationToken ct)
    {
        var entity = await _uow.Portfolio.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(request, entity);
        _uow.Portfolio.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return Ok(_mapper.Map<PortfolioResponse>(entity));
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _uow.Portfolio.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();

        _uow.Portfolio.Remove(entity);
        await _uow.SaveChangesAsync(ct);
        return NoContent();
    }

    [Authorize]
    [HttpPost("upload")]
    [RequestSizeLimit(100_000_000)]
    public async Task<ActionResult<object>> UploadMedia(IFormFile file, CancellationToken ct)
    {
        var path = await _fileStorageService.SaveAsync(file, "portfolio", ct);
        return Ok(new { url = "/" + path });
    }
}

