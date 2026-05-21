using Microsoft.AspNetCore.Mvc;
using Infrastructure.Services.Interfaces;
using Features.Manufacturers.DTOs;

namespace Features.Manufacturers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManufacturersController : ControllerBase
    {
        private readonly IManufacturerService _manufacturerService;

        public ManufacturersController(
            IManufacturerService manufacturerService)
        {
            _manufacturerService = manufacturerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _manufacturerService
                .GetAllAsync(cancellationToken);

            return Ok(result);
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> GetLookup(
            CancellationToken cancellationToken)
        {
            var result = await _manufacturerService
                .GetLookupAsync(cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _manufacturerService
                .GetByIdAsync(id, cancellationToken);

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateManufacturerDto dto,
            CancellationToken cancellationToken)
        {
            var id = await _manufacturerService
                .CreateAsync(dto, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] UpdateManufacturerDto dto,
            CancellationToken cancellationToken)
        {
            await _manufacturerService
                .UpdateAsync(dto, cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            await _manufacturerService
                .DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}