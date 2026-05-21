using Core.Shared.DTOs;
using Features.DeviceItems.DTOs;

namespace Infrastructure.Services.Interfaces
{
    public interface IDeviceItemService
    {
        Task<PagedResultDto<DeviceItemDto>> GetAllAsync(DeviceItemFilterDto? filter = null, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);

        Task<DeviceItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<Guid> CreateAsync(CreateDeviceItemDto dto, CancellationToken cancellationToken = default);

        Task UpdateAsync(UpdateDeviceItemDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

        Task<DeviceItemFiltersOptionsDto> GetFilterOptionsAsync(DeviceItemFilterDto? currentFilter = null, CancellationToken cancellationToken = default);
    }
}
