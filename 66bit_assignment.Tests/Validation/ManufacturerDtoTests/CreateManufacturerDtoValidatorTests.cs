using Features.Manufacturers.DTOs;
using Features.Manufacturers.Validation;
using FluentValidation.TestHelper;

namespace _66bit_assignment.Tests.Validation.ManufacturerDtoTests;

public class CreateManufacturerDtoValidatorTests
{
    private readonly CreateManufacturerDtoValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        var dto = new CreateManufacturerDto
        {
            Name = ""
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_Have_Error_When_Description_Too_Long()
    {
        var dto = new CreateManufacturerDto
        {
            Description = new string('A', 501)
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_Not_Have_Errors_For_Valid_Model()
    {
        var dto = new CreateManufacturerDto
        {
            Name = "Apple",
            Description = "Phones"
        };

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }
}