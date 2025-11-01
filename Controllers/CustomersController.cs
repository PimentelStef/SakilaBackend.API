using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SakilaBackend.API.DTOs;
using SakilaBackend.API.Models;
using SakilaBackend.API.Repositories.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public CustomersController(ICustomerRepository customerRepository, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCustomers()
    {
        var customers = await _customerRepository.GetAllAsync();
        return Ok(_mapper.Map<List<CustomerDto>>(customers));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer == null) return NotFound();
        return Ok(_mapper.Map<CustomerDto>(customer));
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] CustomerDto customerDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var customer = _mapper.Map<Customer>(customerDto);
        customer = await _customerRepository.CreateAsync(customer);
        var created = _mapper.Map<CustomerDto>(customer);
        return CreatedAtAction(nameof(GetCustomerById), new { id = created.CustomerId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, [FromBody] CustomerDto customerDto)
    {
        var existing = await _customerRepository.GetByIdAsync(id);
        if (existing == null) return NotFound();
        _mapper.Map(customerDto, existing);
        await _customerRepository.UpdateAsync(existing);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var deleted = await _customerRepository.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}