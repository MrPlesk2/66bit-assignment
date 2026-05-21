using Features.DeviceTypes.DTOs;

namespace Features.DeviceTypes
{
    public static class DeviceTypeMappings
    {
        public static DeviceTypeDto ToDto(this DeviceType entity)
        {
            return new DeviceTypeDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public static DeviceType ToEntity(
            this CreateDeviceTypeDto dto)
        {
            return new DeviceType
            {
                Name = dto.Name,
                Description = dto.Description
            };
        }
    }
}
