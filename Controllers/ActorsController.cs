using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SakilaBackend.API.DTOs;
using SakilaBackend.API.Models;
using SakilaBackend.API.Repositories.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class ActorsController : ControllerBase
{
    private readonly IActorRepository _actorRepository;
    private readonly IMapper _mapper;

    public ActorsController(IActorRepository actorRepository, IMapper mapper)
    {
        _actorRepository = actorRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllActors()
    {
        var actors = await _actorRepository.GetAllAsync();
        var actorDtos = _mapper.Map<List<ActorDto>>(actors);
        return Ok(actorDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetActorById(int id)
    {
        var actor = await _actorRepository.GetByIdAsync(id);
        if (actor == null) return NotFound();
        return Ok(_mapper.Map<ActorDto>(actor));
    }

    [HttpPost]
    public async Task<IActionResult> CreateActor([FromBody] ActorDto actorDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var actor = _mapper.Map<Actor>(actorDto);
        actor = await _actorRepository.CreateAsync(actor);
        var created = _mapper.Map<ActorDto>(actor);
        return CreatedAtAction(nameof(GetActorById), new { id = created.ActorId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateActor(int id, [FromBody] ActorDto actorDto)
    {
        var existing = await _actorRepository.GetByIdAsync(id);
        if (existing == null) return NotFound();
        _mapper.Map(actorDto, existing);
        await _actorRepository.UpdateAsync(existing);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int id)
    {
        var deleted = await _actorRepository.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}