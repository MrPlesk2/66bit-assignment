using Features.DeviceItems.DTOs;
using Features.DeviceItems.Validation;
using FluentValidation.TestHelper;

namespace _66bit_assignment.Tests.Validation.DeviceItemDtoTests;

public class CreateDeviceItemDtoValidatorTests
{
    private readonly CreateDeviceItemDtoValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_Model_Is_Empty()
    {
        var dto = new CreateDeviceItemDto
        {
            Model = ""
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Model);
    }

    [Fact]
    public void Should_Have_Error_When_Model_Too_Long()
    {
        var dto = new CreateDeviceItemDto
        {
            Model = new string('A', 101)
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Model);
    }

    [Fact]
    public void Should_Have_Error_When_Price_Is_Zero()
    {
        var dto = new CreateDeviceItemDto
        {
            Model = "iPhone",
            Price = 0
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact]
    public void Should_Have_Error_When_Price_Too_Large()
    {
        var dto = new CreateDeviceItemDto
        {
            Model = "iPhone",
            Price = 1_000_001
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact]
    public void Should_Have_Error_When_ManufacturerId_Is_Empty()
    {
        var dto = new CreateDeviceItemDto
        {
            ManufacturerId = Guid.Empty
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.ManufacturerId);
    }

    [Fact]
    public void Should_Have_Error_When_DeviceTypeId_Is_Empty()
    {
        var dto = new CreateDeviceItemDto
        {
            DeviceTypeId = Guid.Empty
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.DeviceTypeId);
    }

    [Fact]
    public void Should_Have_Error_When_CountryId_Is_Empty()
    {
        var dto = new CreateDeviceItemDto
        {
            CountryId = Guid.Empty
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.CountryId);
    }

    [Fact]
    public void Should_Not_Have_Errors_For_Valid_Model()
    {
        var dto = new CreateDeviceItemDto
        {
            Model = "iPhone",
            Price = 2500,
            ManufacturerId = Guid.NewGuid(),
            DeviceTypeId = Guid.NewGuid(),
            CountryId = Guid.NewGuid()
        };

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }
}