using Microsoft.AspNetCore.Mvc;
using Infrastructure.Services.Interfaces;
using Features.DeviceTypes.DTOs;

namespace Features.DeviceTypes
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeviceTypesController : ControllerBase
    {
        private readonly IDeviceTypeService _deviceTypeService;

        public DeviceTypesController(
            IDeviceTypeService deviceTypeService)
        {
            _deviceTypeService = deviceTypeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _deviceTypeService
                .GetAllAsync(cancellationToken);

            return Ok(result);
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> GetLookup(
            CancellationToken cancellationToken)
        {
            var result = await _deviceTypeService
                .GetLookupAsync(cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _deviceTypeService
                .GetByIdAsync(id, cancellationToken);

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateDeviceTypeDto dto,
            CancellationToken cancellationToken)
        {
            var id = await _deviceTypeService
                .CreateAsync(dto, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] UpdateDeviceTypeDto dto,
            CancellationToken cancellationToken)
        {
            await _deviceTypeService
                .UpdateAsync(dto, cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            await _deviceTypeService
                .DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}