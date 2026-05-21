using Microsoft.EntityFrameworkCore;
using Infrastructure.Services.Interfaces;
using Infrastructure.Repository;
using Features.DeviceItems;
using Features.DeviceItems.DTOs;
using Core.Shared.DTOs;
using Core.Exceptions;
using Features.DeviceItems.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Infrastructure.Services.Implementations
{
    public class DeviceItemService : IDeviceItemService
    {
        private readonly IRepository<DeviceItem> _repository;
        private readonly IHubContext<DeviceItemsHub>? _hubContext;

        public DeviceItemService(
            IRepository<DeviceItem> repository,
            IHubContext<DeviceItemsHub>? hubContext = null)
        {
            _repository = repository;
            _hubContext = hubContext;
        }

        public async Task<PagedResultDto<DeviceItemDto>> GetAllAsync(
            DeviceItemFilterDto? filter = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyIncludes(_repository.Query())
                .AsNoTracking();

            query = ApplyFilters(query, filter, ignoreManufacturer: false, ignoreDeviceType: false);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.Model)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => x.ToDto())
                .ToListAsync(cancellationToken);

            return new PagedResultDto<DeviceItemDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<DeviceItemDto?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await ApplyIncludes(_repository.Query())
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return entity is null ? null : entity.ToDto();
        }

        public async Task<Guid> CreateAsync(
            CreateDeviceItemDto dto,
            CancellationToken cancellationToken = default)
        {
            var entity = dto.ToEntity();

            await _repository.AddAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            await NotifyChangedAsync(cancellationToken);

            return entity.Id;
        }

        public async Task UpdateAsync(
            UpdateDeviceItemDto dto,
            CancellationToken cancellationToken = default)
        {
            var entity = await _repository.Query()
                .FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);

            if (entity is null)
            {
                throw new EntityNotFoundException(nameof(DeviceItem), dto.Id);
            }

            entity.Model = dto.Model;
            entity.Price = dto.Price;
            entity.ImageUrl = dto.ImageUrl;
            entity.ManufacturerId = dto.ManufacturerId;
            entity.DeviceTypeId = dto.DeviceTypeId;
            entity.CountryId = dto.CountryId;

            _repository.Update(entity);
            await _repository.SaveChangesAsync(cancellationToken);

            await NotifyChangedAsync(cancellationToken);
        }

        public async Task DeleteAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await _repository.Query()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entity is null)
            {
                throw new EntityNotFoundException(nameof(DeviceItem), id);
            }

            _repository.Delete(entity);
            await _repository.SaveChangesAsync(cancellationToken);

            await NotifyChangedAsync(cancellationToken);
        }

        public async Task<DeviceItemFiltersOptionsDto> GetFilterOptionsAsync(
            DeviceItemFilterDto? currentFilter = null,
            CancellationToken cancellationToken = default)
        {
            currentFilter ??= new DeviceItemFilterDto();

            var baseQuery = ApplyIncludes(_repository.Query())
                .AsNoTracking();

            var manufacturers = await baseQuery
                .Where(x => !currentFilter.DeviceTypeId.HasValue || x.DeviceTypeId == currentFilter.DeviceTypeId.Value)
                .ApplyPriceFilters(currentFilter)
                .Select(x => new
                {
                    x.ManufacturerId,
                    x.Manufacturer.Name
                })
                .Distinct()
                .OrderBy(x => x.Name)
                .Select(x => new LookupDto
                {
                    Id = x.ManufacturerId,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);

            var deviceTypes = await baseQuery
                .Where(x => !currentFilter.ManufacturerId.HasValue || x.ManufacturerId == currentFilter.ManufacturerId.Value)
                .ApplyPriceFilters(currentFilter)
                .Select(x => new
                {
                    x.DeviceTypeId,
                    x.DeviceType.Name
                })
                .Distinct()
                .OrderBy(x => x.Name)
                .Select(x => new LookupDto
                {
                    Id = x.DeviceTypeId,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);

            return new DeviceItemFiltersOptionsDto
            {
                Manufacturers = manufacturers,
                DeviceTypes = deviceTypes
            };
        }

        private async Task NotifyChangedAsync(CancellationToken cancellationToken)
        {
            if (_hubContext is null)
            {
                return;
            }

            try
            {
                await _hubContext.Clients.All.SendAsync("DeviceItemsChanged", cancellationToken);
            }
            catch
            {
                // realtime-уведомление не должно ломать CRUD
            }
        }

        private static IQueryable<DeviceItem> ApplyIncludes(IQueryable<DeviceItem> query)
        {
            return query
                .Include(x => x.Manufacturer)
                .Include(x => x.DeviceType)
                .Include(x => x.Country);
        }

        private static IQueryable<DeviceItem> ApplyFilters(
            IQueryable<DeviceItem> query,
            DeviceItemFilterDto? filter,
            bool ignoreManufacturer,
            bool ignoreDeviceType)
        {
            if (filter is null)
            {
                return query;
            }

            if (!ignoreManufacturer && filter.ManufacturerId.HasValue)
            {
                query = query.Where(x => x.ManufacturerId == filter.ManufacturerId.Value);
            }

            if (!ignoreDeviceType && filter.DeviceTypeId.HasValue)
            {
                query = query.Where(x => x.DeviceTypeId == filter.DeviceTypeId.Value);
            }

            query = query.ApplyPriceFilters(filter);

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim().ToLower();

                query = query.Where(x =>
                    x.Model.ToLower().Contains(search) ||
                    x.Manufacturer.Name.ToLower().Contains(search) ||
                    x.DeviceType.Name.ToLower().Contains(search));
            }

            return query;
        }
    }

    internal static class DeviceItemQueryExtensions
    {
        internal static IQueryable<DeviceItem> ApplyPriceFilters(
            this IQueryable<DeviceItem> query,
            DeviceItemFilterDto? filter)
        {
            if (filter is null)
            {
                return query;
            }

            if (filter.PriceFrom.HasValue)
            {
                query = query.Where(x => x.Price >= filter.PriceFrom.Value);
            }

            if (filter.PriceTo.HasValue)
            {
                query = query.Where(x => x.Price <= filter.PriceTo.Value);
            }

            return query;
        }
    }
}