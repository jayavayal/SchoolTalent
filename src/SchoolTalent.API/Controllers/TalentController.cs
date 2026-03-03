using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolTalent.API.DTOs;
using SchoolTalent.Application.Interfaces.Repositories;
using SchoolTalent.Domain.Entities;

namespace SchoolTalent.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TalentController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public TalentController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<TalentResponse>>> GetByStudent(int studentId, CancellationToken ct)
    {
        var data = await _uow.Talents.GetByStudentIdAsync(studentId, ct);
        return Ok(_mapper.Map<IEnumerable<TalentResponse>>(data));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TalentResponse>> GetById(int id, CancellationToken ct)
    {
        var entity = await _uow.Talents.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();
        return Ok(_mapper.Map<TalentResponse>(entity));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<TalentResponse>> Create([FromBody] TalentCreateRequest request, CancellationToken ct)
    {
        var entity = _mapper.Map<Talent>(request);
        entity.CreatedAt = DateTime.UtcNow;
        await _uow.Talents.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.TalentId }, _mapper.Map<TalentResponse>(entity));
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TalentResponse>> Update(int id, [FromBody] TalentUpdateRequest request, CancellationToken ct)
    {
        var entity = await _uow.Talents.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(request, entity);
        _uow.Talents.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return Ok(_mapper.Map<TalentResponse>(entity));
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _uow.Talents.GetByIdAsync(id, ct);
        if (entity is null) return NotFound();

        _uow.Talents.Remove(entity);
        await _uow.SaveChangesAsync(ct);
        return NoContent();
    }
}

