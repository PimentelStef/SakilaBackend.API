using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SakilaBackend.API.DTOs;
using SakilaBackend.API.Models;
using SakilaBackend.API.Repositories.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class StaffsController : ControllerBase
{
    private readonly IStaffRepository _staffRepository;
    private readonly IMapper _mapper;

    public StaffsController(IStaffRepository staffRepository, IMapper mapper)
    {
        _staffRepository = staffRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllStaffs()
    {
        var staffs = await _staffRepository.GetAllAsync();
        return Ok(_mapper.Map<List<StaffDto>>(staffs));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetStaffById(int id)
    {
        var staff = await _staffRepository.GetByIdAsync(id);
        if (staff == null) return NotFound();
        return Ok(_mapper.Map<StaffDto>(staff));
    }

    [HttpPost]
    public async Task<IActionResult> CreateStaff([FromBody] StaffDto staffDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var staff = _mapper.Map<Staff>(staffDto);
        staff = await _staffRepository.CreateAsync(staff);
        var created = _mapper.Map<StaffDto>(staff);
        return CreatedAtAction(nameof(GetStaffById), new { id = created.StaffId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStaff(int id, [FromBody] StaffDto staffDto)
    {
        var existing = await _staffRepository.GetByIdAsync(id);
        if (existing == null) return NotFound();
        _mapper.Map(staffDto, existing);
        await _staffRepository.UpdateAsync(existing);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStaff(int id)
    {
        var deleted = await _staffRepository.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}