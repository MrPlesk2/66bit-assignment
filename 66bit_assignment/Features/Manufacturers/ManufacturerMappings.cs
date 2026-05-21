using Features.Manufacturers.DTOs;

namespace Features.Manufacturers
{

    public static class ManufacturerMappings
    {
        public static ManufacturerDto ToDto(this Manufacturer entity)
        {
            return new ManufacturerDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public static Manufacturer ToEntity(
            this CreateManufacturerDto dto)
        {
            return new Manufacturer
            {
                Name = dto.Name,
                Description = dto.Description
            };
        }
    }
}
