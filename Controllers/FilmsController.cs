using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SakilaBackend.API.DTOs;
using SakilaBackend.API.Models;
using SakilaBackend.API.Repositories.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class FilmsController : ControllerBase
{
    private readonly IFilmRepository _filmRepository;
    private readonly IMapper _mapper;

    public FilmsController(IFilmRepository filmRepository, IMapper mapper)
    {
        _filmRepository = filmRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllFilms()
    {
        var films = await _filmRepository.GetAllAsync();
        return Ok(_mapper.Map<List<FilmDto>>(films));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetFilmById(int id)
    {
        var film = await _filmRepository.GetByIdAsync(id);
        if (film == null) return NotFound();
        return Ok(_mapper.Map<FilmDto>(film));
    }

    [HttpPost]
    public async Task<IActionResult> CreateFilm([FromBody] FilmDto filmDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var film = _mapper.Map<Film>(filmDto);
        film = await _filmRepository.CreateAsync(film);
        var created = _mapper.Map<FilmDto>(film);
        return CreatedAtAction(nameof(GetFilmById), new { id = created.FilmId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateFilm(int id, [FromBody] FilmDto filmDto)
    {
        var existing = await _filmRepository.GetByIdAsync(id);
        if (existing == null) return NotFound();
        _mapper.Map(filmDto, existing);
        await _filmRepository.UpdateAsync(existing);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFilm(int id)
    {
        var deleted = await _filmRepository.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}