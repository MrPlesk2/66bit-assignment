using Features.Manufacturers.DTOs;
using Features.Manufacturers;
using FluentAssertions;

namespace _66bit_assignment.Tests.Mappings;

public class ManufacturerMappingsTests
{
    [Fact]
    public void ToDto_Should_Map_Manufacturer_To_ManufacturerDto()
    {
        var entity = new Manufacturer
        {
            Id = Guid.NewGuid(),
            Name = "Samsung",
            Description = "Electronics",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var result = entity.ToDto();

        result.Id.Should().Be(entity.Id);
        result.Name.Should().Be(entity.Name);
        result.Description.Should().Be(entity.Description);
        result.CreatedAt.Should().Be(entity.CreatedAt);
        result.UpdatedAt.Should().Be(entity.UpdatedAt);
    }

    [Fact]
    public void ToEntity_Should_Map_CreateManufacturerDto_To_Manufacturer()
    {
        var dto = new CreateManufacturerDto
        {
            Name = "Apple",
            Description = "Phones"
        };

        var result = dto.ToEntity();

        result.Name.Should().Be(dto.Name);
        result.Description.Should().Be(dto.Description);
    }
}