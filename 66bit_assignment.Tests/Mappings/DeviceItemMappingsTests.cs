using Features.DeviceItems.DTOs;
using Features.DeviceItems;
using Features.Manufacturers;
using Features.DeviceTypes;
using Features.Countries;
using FluentAssertions;

namespace _66bit_assignment.Tests.Mappings;

public class DeviceItemMappingsTests
{
    [Fact]
    public void ToDto_Should_Map_DeviceItem_To_DeviceItemDto()
    {
        var manufacturer = new Manufacturer
        {
            Id = Guid.NewGuid(),
            Name = "Apple"
        };

        var deviceType = new DeviceType
        {
            Id = Guid.NewGuid(),
            Name = "Phone"
        };

        var country = new Country
        {
            Id = Guid.NewGuid(),
            Name = "USA"
        };

        var entity = new DeviceItem
        {
            Id = Guid.NewGuid(),
            Model = "iPhone 15",
            Price = 2500,
            ImageUrl = "image.jpg",

            ManufacturerId = manufacturer.Id,
            Manufacturer = manufacturer,

            DeviceTypeId = deviceType.Id,
            DeviceType = deviceType,

            CountryId = country.Id,
            Country = country,

            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var result = entity.ToDto();

        result.Id.Should().Be(entity.Id);
        result.Model.Should().Be(entity.Model);
        result.Price.Should().Be(entity.Price);
        result.ImageUrl.Should().Be(entity.ImageUrl);

        result.ManufacturerId.Should().Be(manufacturer.Id);
        result.ManufacturerName.Should().Be(manufacturer.Name);

        result.DeviceTypeId.Should().Be(deviceType.Id);
        result.DeviceTypeName.Should().Be(deviceType.Name);

        result.CountryId.Should().Be(country.Id);
        result.CountryName.Should().Be(country.Name);

        result.CreatedAt.Should().Be(entity.CreatedAt);
        result.UpdatedAt.Should().Be(entity.UpdatedAt);
    }

    [Fact]
    public void ToEntity_Should_Map_CreateDeviceItemDto_To_DeviceItem()
    {
        var dto = new CreateDeviceItemDto
        {
            Model = "Galaxy S24",
            Price = 1800,
            ImageUrl = "img.png",

            ManufacturerId = Guid.NewGuid(),
            DeviceTypeId = Guid.NewGuid(),
            CountryId = Guid.NewGuid()
        };

        var result = dto.ToEntity();

        result.Model.Should().Be(dto.Model);
        result.Price.Should().Be(dto.Price);
        result.ImageUrl.Should().Be(dto.ImageUrl);

        result.ManufacturerId.Should().Be(dto.ManufacturerId);
        result.DeviceTypeId.Should().Be(dto.DeviceTypeId);
        result.CountryId.Should().Be(dto.CountryId);
    }
}