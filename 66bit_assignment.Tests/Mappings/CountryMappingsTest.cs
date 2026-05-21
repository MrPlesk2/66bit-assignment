using Features.Countries.DTOs;
using Features.Countries;
using FluentAssertions;

namespace _66bit_assignment.Tests.Mappings;

public class CountryMappingsTests
{
    [Fact]
    public void ToDto_Should_Map_Country_To_CountryDto()
    {
        var entity = new Country
        {
            Id = Guid.NewGuid(),
            Name = "USA"
        };

        var result = entity.ToDto();

        result.Id.Should().Be(entity.Id);
        result.Name.Should().Be(entity.Name);
    }

    [Fact]
    public void ToEntity_Should_Map_CreateCountryDto_To_Country()
    {
        var dto = new CreateCountryDto
        {
            Name = "Germany"
        };

        var result = dto.ToEntity();

        result.Name.Should().Be(dto.Name);
    }
}