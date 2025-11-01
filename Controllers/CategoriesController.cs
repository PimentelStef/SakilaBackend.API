using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SakilaBackend.API.DTOs;
using SakilaBackend.API.Models;
using SakilaBackend.API.Repositories.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public CategoriesController(ICategoryRepository categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return Ok(_mapper.Map<List<CategoryDto>>(categories));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategoryById(byte id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null) return NotFound();
        return Ok(_mapper.Map<CategoryDto>(category));
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory([FromBody] CategoryDto categoryDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var category = _mapper.Map<Category>(categoryDto);
        category = await _categoryRepository.CreateAsync(category);
        var created = _mapper.Map<CategoryDto>(category);
        return CreatedAtAction(nameof(GetCategoryById), new { id = created.CategoryId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(byte id, [FromBody] CategoryDto categoryDto)
    {
        var existing = await _categoryRepository.GetByIdAsync(id);
        if (existing == null) return NotFound();
        _mapper.Map(categoryDto, existing);
        await _categoryRepository.UpdateAsync(existing);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(byte id)
    {
        var deleted = await _categoryRepository.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}