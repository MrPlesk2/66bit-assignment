using Core.Shared.DTOs;
using Features.Manufacturers.DTOs;

namespace Infrastructure.Services.Interfaces
{
    public interface IManufacturerService
    {
        Task<List<ManufacturerDto>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<List<LookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);

        Task<ManufacturerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<Guid> CreateAsync(CreateManufacturerDto dto, CancellationToken cancellationToken = default);

        Task UpdateAsync(UpdateManufacturerDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
