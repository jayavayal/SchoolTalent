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
public sealed class StudentController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _fileStorageService;

    public StudentController(IUnitOfWork uow, IMapper mapper, IFileStorageService fileStorageService)
    {
        _uow = uow;
        _mapper = mapper;
        _fileStorageService = fileStorageService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentResponse>>> GetAll(CancellationToken ct)
    {
        var data = await _uow.Students.GetAllAsync(ct);
        return Ok(_mapper.Map<IEnumerable<StudentResponse>>(data));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponse>> GetById(int id, CancellationToken ct)
    {
        var entity = await _uow.Students.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();
        return Ok(_mapper.Map<StudentResponse>(entity));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<StudentResponse>> Create([FromBody] StudentCreateRequest request, CancellationToken ct)
    {
        var entity = _mapper.Map<Student>(request);
        entity.CreatedAt = DateTime.UtcNow;
        await _uow.Students.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.StudentId }, _mapper.Map<StudentResponse>(entity));
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentResponse>> Update(int id, [FromBody] StudentUpdateRequest request, CancellationToken ct)
    {
        var entity = await _uow.Students.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(request, entity);
        _uow.Students.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return Ok(_mapper.Map<StudentResponse>(entity));
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _uow.Students.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();

        _uow.Students.Remove(entity);
        await _uow.SaveChangesAsync(ct);
        return NoContent();
    }

    [Authorize]
    [HttpPost("upload-photo")]
    [RequestSizeLimit(25_000_000)]
    public async Task<ActionResult<object>> UploadPhoto(IFormFile file, CancellationToken ct)
    {
        var path = await _fileStorageService.SaveAsync(file, "photos", ct);
        return Ok(new { url = "/" + path });
    }
}

