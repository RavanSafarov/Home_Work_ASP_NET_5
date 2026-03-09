using Home_Work_3_ASPNET.Common;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.DTO.Customer_DTOs;
using Home_Work_3_ASPNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Home_Work_3_ASPNET.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet("all")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CustomerReadDto>>>> GetAll()
    {
        var customer = await _customerService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<CustomerReadDto>>.SuccessResponse(customer, "Customers retrieved successfully"));
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<ActionResult<ApiResponse<PagedResult<CustomerReadDto>>>> GetPaged([FromQuery] CustomerQueryParams customerQueryParams)
    {
        var customer = await _customerService.GetPagedAsync(customerQueryParams);
        return Ok(ApiResponse<PagedResult<CustomerReadDto>>.SuccessResponse(customer, "Customers retrieved successfully"));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<ActionResult<ApiResponse<CustomerReadDto>>> Create([FromBody] CustomerCreateUpdateDto customerCreateUpdate)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<CustomerReadDto>.ErrorResponse("Invalid request data"));
        }

        var createdCustomer = await _customerService.CreateAsync(customerCreateUpdate);

        return CreatedAtAction(nameof(GetById),
            new { id = createdCustomer.Id },
            ApiResponse<CustomerReadDto>.SuccessResponse(createdCustomer, "Customer created successfully"));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<ActionResult<ApiResponse<CustomerReadDto>>> GetById(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);
        if (customer is null)
        {
            return NotFound(ApiResponse<CustomerReadDto>.ErrorResponse($"Customer with this ID {id} was not found"));
        }
        return Ok(ApiResponse<CustomerReadDto>.SuccessResponse(customer, "Customer was found successfully"));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<CustomerReadDto>>> Delete(int id)
    {
        var isDeleted = await _customerService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound(ApiResponse<CustomerReadDto>.ErrorResponse($"Customer with this ID {id} was not found"));
        }
        return Ok(ApiResponse<CustomerReadDto>.SuccessResponse(null, "Customer was deleted successfully"));
    }

    [HttpPatch("{id}/archive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Manager, Admin")]
    public async Task<ActionResult<ApiResponse<CustomerReadDto>>> Archive(int id)
    {
        var result = await _customerService.ArchiveAsync(id);
        if (!result)
        {
            return NotFound(ApiResponse<CustomerReadDto>.ErrorResponse($"Customer with ID {id} not found"));
        }
        return Ok(ApiResponse<CustomerReadDto>.SuccessResponse(null, "Customer archived successfully"));
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Manager, Admin")]
    public async Task<ActionResult<ApiResponse<CustomerReadDto>>> Update(int id, [FromBody] CustomerCreateUpdateDto customerCreateUpdate)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<CustomerReadDto>.ErrorResponse("Invalid request data"));
        }

        var updatedCustomer = await _customerService.UpdateAsync(id, customerCreateUpdate);

        if (updatedCustomer is null)
        {
            return NotFound(ApiResponse<CustomerReadDto>.ErrorResponse($"Customer with ID {id} not found"));
        }

        return Ok(ApiResponse<CustomerReadDto>.SuccessResponse(updatedCustomer, "Customer updated successfully"));
    }
}
