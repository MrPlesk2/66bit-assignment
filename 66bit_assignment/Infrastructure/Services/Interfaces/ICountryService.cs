using Core.Shared.DTOs;
using Features.Countries.DTOs;

namespace Infrastructure.Services.Interfaces
{
    public interface ICountryService
    {
        Task<List<CountryDto>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<List<LookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);

        Task<CountryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<Guid> CreateAsync(CreateCountryDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
