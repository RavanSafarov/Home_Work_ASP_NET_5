using Home_Work_3_ASPNET.Common;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.DTO.Invoice_DTOs;
using Home_Work_3_ASPNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Home_Work_3_ASPNET.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InvoiceRowController : ControllerBase
{
    private readonly IInvoiceRowService _invoiceRowService;

    public InvoiceRowController(IInvoiceRowService invoiceRowService)
    {
        _invoiceRowService = invoiceRowService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<ActionResult<ApiResponse<IEnumerable<InvoiceRowReadDto>>>> GetAll()
    {
        var rows = await _invoiceRowService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<InvoiceRowReadDto>>.SuccessResponse(rows, "InvoiceRows retrieved successfully"));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<ActionResult<ApiResponse<InvoiceRowReadDto>>> GetById(int id)
    {
        var row = await _invoiceRowService.GetByIdAsync(id);
        if (row is null)
        {
            return NotFound(ApiResponse<InvoiceRowReadDto>.ErrorResponse($"InvoiceRow with ID {id} not found"));
        }
        return Ok(ApiResponse<InvoiceRowReadDto>.SuccessResponse(row, "InvoiceRow retrieved successfully"));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Manager, Admin")]
    public async Task<ActionResult<ApiResponse<InvoiceRowReadDto>>> Create([FromBody] InvoiceRowCreateUpdateDto rowCreate)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<InvoiceRowReadDto>.ErrorResponse("Invalid request data"));
        }

        var createdRow = await _invoiceRowService.CreateAsync(rowCreate);
        if (createdRow is null)
        {
            return BadRequest(ApiResponse<InvoiceRowReadDto>.ErrorResponse("Invoice not found or invoice is not in Created status"));
        }

        return CreatedAtAction(nameof(GetById), new { id = createdRow.Id },
            ApiResponse<InvoiceRowReadDto>.SuccessResponse(createdRow, "InvoiceRow created successfully"));
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Manager, Admin")]
    public async Task<ActionResult<ApiResponse<InvoiceRowReadDto>>> Update(int id, [FromBody] InvoiceRowCreateUpdateDto rowUpdate)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<InvoiceRowReadDto>.ErrorResponse("Invalid request data"));

        var updatedRow = await _invoiceRowService.UpdateAsync(id, rowUpdate);
        if (updatedRow is null)
        {
            return NotFound(ApiResponse<InvoiceRowReadDto>.ErrorResponse($"InvoiceRow with ID {id} not found"));
        }

        return Ok(ApiResponse<InvoiceRowReadDto>.SuccessResponse(updatedRow, "InvoiceRow updated successfully"));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<InvoiceRowReadDto>>> Delete(int id)
    {
        var isDeleted = await _invoiceRowService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound(ApiResponse<InvoiceRowReadDto>.ErrorResponse($"InvoiceRow with ID {id} not found"));
        }
        return Ok(ApiResponse<InvoiceRowReadDto>.SuccessResponse(null, "InvoiceRow deleted successfully"));
    }
}