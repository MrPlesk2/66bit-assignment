using Features.Countries.DTOs;

namespace Features.Countries
{
    public static class CountryMappings
    {
        public static CountryDto ToDto(this Country entity)
        {
            return new CountryDto
            {
                Id = entity.Id,
                Name = entity.Name
            };
        }

        public static Country ToEntity(
            this CreateCountryDto dto)
        {
            return new Country
            {
                Name = dto.Name
            };
        }
    }
}
