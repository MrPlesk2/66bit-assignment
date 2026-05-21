using Features.DeviceItems.DTOs;

namespace Features.DeviceItems
{
    public static class DeviceItemMappings
    {
        public static DeviceItemDto ToDto(this DeviceItem entity)
        {
            return new DeviceItemDto
            {
                Id = entity.Id,
                Model = entity.Model,
                Price = entity.Price,
                ImageUrl = entity.ImageUrl,

                ManufacturerId = entity.ManufacturerId,
                ManufacturerName = entity.Manufacturer?.Name ?? string.Empty,

                DeviceTypeId = entity.DeviceTypeId,
                DeviceTypeName = entity.DeviceType?.Name ?? string.Empty,

                CountryId = entity.CountryId,
                CountryName = entity.Country?.Name ?? string.Empty,

                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public static DeviceItem ToEntity(this CreateDeviceItemDto dto)
        {
            return new DeviceItem
            {
                Model = dto.Model,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl,

                ManufacturerId = dto.ManufacturerId,
                DeviceTypeId = dto.DeviceTypeId,
                CountryId = dto.CountryId
            };
        }
    }
}
