using Features.DeviceTypes.DTOs;
using Features.DeviceTypes;
using FluentAssertions;

namespace _66bit_assignment.Tests.Mappings;

public class DeviceTypeMappingsTests
{
    [Fact]
    public void ToDto_Should_Map_DeviceType_To_DeviceTypeDto()
    {
        var entity = new DeviceType
        {
            Id = Guid.NewGuid(),
            Name = "Phone",
            Description = "Smartphones",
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
    public void ToEntity_Should_Map_CreateDeviceTypeDto_To_DeviceType()
    {
        var dto = new CreateDeviceTypeDto
        {
            Name = "TV",
            Description = "Televisions"
        };

        var result = dto.ToEntity();

        result.Name.Should().Be(dto.Name);
        result.Description.Should().Be(dto.Description);
    }
}