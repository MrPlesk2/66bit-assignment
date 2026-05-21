using Features.DeviceItems.DTOs;
using Features.DeviceItems.Validation;
using FluentValidation.TestHelper;

namespace _66bit_assignment.Tests.Validation.DeviceFilterDtoTests;

public class DeviceFilterDtoValidatorTests
{
    private readonly DeviceFilterDtoValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_PriceFrom_Negative()
    {
        var dto = new DeviceItemFilterDto
        {
            PriceFrom = -1
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.PriceFrom);
    }

    [Fact]
    public void Should_Have_Error_When_PriceTo_Less_Than_PriceFrom()
    {
        var dto = new DeviceItemFilterDto
        {
            PriceFrom = 500,
            PriceTo = 100
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.PriceTo);
    }

    [Fact]
    public void Should_Have_Error_When_Search_Too_Long()
    {
        var dto = new DeviceItemFilterDto
        {
            Search = new string('A', 101)
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Search);
    }

    [Fact]
    public void Should_Not_Have_Errors_For_Valid_Filter()
    {
        var dto = new DeviceItemFilterDto
        {
            PriceFrom = 100,
            PriceTo = 1000,
            Search = "iphone"
        };

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }
}