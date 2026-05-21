using Features.Countries.DTOs;
using Features.Countries.Validation;
using FluentValidation.TestHelper;

namespace _66bit_assignment.Tests.Validation.CountryDtoTests;

public class CreateCountryDtoValidatorTests
{
    private readonly CreateCountryDtoValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        var dto = new CreateCountryDto
        {
            Name = ""
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_Have_Error_When_Name_Too_Long()
    {
        var dto = new CreateCountryDto
        {
            Name = new string('A', 101)
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_Not_Have_Error_For_Valid_Model()
    {
        var dto = new CreateCountryDto
        {
            Name = "Germany"
        };

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }
}