using Microsoft.AspNetCore.Mvc;
using Core.Shared.DTOs;
using Infrastructure.Services.Interfaces;
using Features.DeviceItems.DTOs;

namespace Features.DeviceItems;

[ApiController]
[Route("api/[controller]")]
public class DeviceItemsController : ControllerBase
{
    private readonly IDeviceItemService _deviceItemService;

    public DeviceItemsController(IDeviceItemService deviceItemService)
    {
        _deviceItemService = deviceItemService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] DeviceItemFilterDto filter,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _deviceItemService.GetAllAsync(filter, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("filter-options")]
    public async Task<IActionResult> GetFilterOptions(
        [FromQuery] DeviceItemFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var result = await _deviceItemService.GetFilterOptionsAsync(filter, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _deviceItemService.GetByIdAsync(id, cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateDeviceItemDto dto,
        CancellationToken cancellationToken = default)
    {
        var id = await _deviceItemService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateDeviceItemDto dto,
        CancellationToken cancellationToken = default)
    {
        dto.Id = id;
        await _deviceItemService.UpdateAsync(dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await _deviceItemService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}