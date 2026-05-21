using Features.DeviceItems.DTOs;
using Features.DeviceItems.Validation;
using FluentValidation.TestHelper;

namespace _66bit_assignment.Tests.Validation.DeviceItemDtoTests;

public class UpdateDeviceItemDtoValidatorTests
{
    private readonly UpdateDeviceItemDtoValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_Id_Is_Empty()
    {
        var dto = new UpdateDeviceItemDto
        {
            Id = Guid.Empty
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_Have_Error_When_Model_Is_Empty()
    {
        var dto = new UpdateDeviceItemDto
        {
            Model = ""
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Model);
    }

    [Fact]
    public void Should_Have_Error_When_Price_Invalid()
    {
        var dto = new UpdateDeviceItemDto
        {
            Price = -1
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact]
    public void Should_Not_Have_Errors_For_Valid_Model()
    {
        var dto = new UpdateDeviceItemDto
        {
            Id = Guid.NewGuid(),
            Model = "Galaxy",
            Price = 1000,
            ManufacturerId = Guid.NewGuid(),
            DeviceTypeId = Guid.NewGuid(),
            CountryId = Guid.NewGuid()
        };

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }
}