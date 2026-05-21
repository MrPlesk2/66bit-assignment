using Core.Shared.DTOs;
using Features.DeviceTypes.DTOs;

namespace Infrastructure.Services.Interfaces
{
    public interface IDeviceTypeService
    {
        Task<List<DeviceTypeDto>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<List<LookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);

        Task<DeviceTypeDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<Guid> CreateAsync(CreateDeviceTypeDto dto, CancellationToken cancellationToken = default);

        Task UpdateAsync(UpdateDeviceTypeDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
