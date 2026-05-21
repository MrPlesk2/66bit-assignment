using Microsoft.AspNetCore.Mvc;
using Infrastructure.Services.Interfaces;
using Features.Countries.DTOs;

namespace Features.Countries
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;

        public CountriesController(
            ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _countryService
                .GetAllAsync(cancellationToken);

            return Ok(result);
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> GetLookup(
            CancellationToken cancellationToken)
        {
            var result = await _countryService
                .GetLookupAsync(cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _countryService
                .GetByIdAsync(id, cancellationToken);

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateCountryDto dto,
            CancellationToken cancellationToken)
        {
            var id = await _countryService
                .CreateAsync(dto, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                id);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            await _countryService
                .DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}