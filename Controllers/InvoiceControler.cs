using Home_Work_3_ASPNET.Common;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.DTO.Invoice_DTOs;
using Home_Work_3_ASPNET.Models;
using Home_Work_3_ASPNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Home_Work_3_ASPNET.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class InvoiceController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoiceController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpGet("all")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<ActionResult<ApiResponse<IEnumerable<InvoiceReadDto>>>> GetAll([FromQuery] bool includeArchived = false)
    {
        var invoices = await _invoiceService.GetAllAsync(includeArchived);
        return Ok(ApiResponse<IEnumerable<InvoiceReadDto>>.SuccessResponse(invoices, "Invoices retrieved successfully"));
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<ActionResult<ApiResponse<PagedResult<InvoiceReadDto>>>> GetPaged([FromQuery] InvoiceQueryParams invoiceQueryParams)
    {
        var invoices = await _invoiceService.GetPagedAsync(invoiceQueryParams);
        return Ok(ApiResponse<PagedResult<InvoiceReadDto>>.SuccessResponse(invoices, "Invoices retrieved successfully"));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<ActionResult<ApiResponse<InvoiceReadDto>>> GetById(int id)
    {
        var invoice = await _invoiceService.GetByIdAsync(id);
        if (invoice is null)
        {
            return NotFound(ApiResponse<InvoiceReadDto>.ErrorResponse($"Invoice with ID {id} not found"));
        }
        return Ok(ApiResponse<InvoiceReadDto>.SuccessResponse(invoice, "Invoice retrieved successfully"));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Manager, Admin")]
    public async Task<ActionResult<ApiResponse<InvoiceReadDto>>> Create([FromBody] InvoiceCreateUpdateDto invoiceCreate)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<InvoiceReadDto>.ErrorResponse("Invalid request data"));
        }

        var createdInvoice = await _invoiceService.CreateAsync(invoiceCreate);

        return CreatedAtAction(nameof(GetById),
            new { id = createdInvoice.Id },
            ApiResponse<InvoiceReadDto>.SuccessResponse(createdInvoice, "Invoice created successfully"));
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Manager, Admin")]
    public async Task<ActionResult<ApiResponse<InvoiceReadDto>>> Update(int id, [FromBody] InvoiceCreateUpdateDto invoiceUpdate)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<InvoiceReadDto>.ErrorResponse("Invalid request data"));

        var updatedInvoice = await _invoiceService.UpdateAsync(id, invoiceUpdate);
        if (updatedInvoice is null)
        {
            return NotFound(ApiResponse<InvoiceReadDto>.ErrorResponse($"Invoice with ID {id} not found"));
        }

        return Ok(ApiResponse<InvoiceReadDto>.SuccessResponse(updatedInvoice, "Invoice updated successfully"));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<InvoiceReadDto>>> Delete(int id)
    {
        var isDeleted = await _invoiceService.DeleteAsync(id);
        if (!isDeleted)
            return NotFound(ApiResponse<InvoiceReadDto>.ErrorResponse($"Invoice with ID {id} not found"));

        return Ok(ApiResponse<InvoiceReadDto>.SuccessResponse(null, "Invoice deleted successfully"));
    }

    [HttpPatch("{id}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Manager, Admin")]
    public async Task<ActionResult<ApiResponse<InvoiceReadDto>>> ChangeStatus(int id, [FromQuery] Invoice.InvoiceStatus newStatus)
    {
        var invoice = await _invoiceService.ChangeStatusAsync(id, newStatus);
        if (invoice is null)
        {
            return NotFound(ApiResponse<InvoiceReadDto>.ErrorResponse($"Invoice with ID {id} not found"));
        }
        return Ok(ApiResponse<InvoiceReadDto>.SuccessResponse(invoice, "Invoice status updated successfully"));
    }

    [HttpPatch("{id}/archive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Manager, Admin")]
    public async Task<ActionResult<ApiResponse<InvoiceReadDto>>> Archive(int id)
    {
        var result = await _invoiceService.ArchiveAsync(id);
        if (!result)
            return NotFound(ApiResponse<InvoiceReadDto>.ErrorResponse($"Invoice with ID {id} not found"));

        return Ok(ApiResponse<InvoiceReadDto>.SuccessResponse(null, "Invoice archived successfully"));
    }
}
