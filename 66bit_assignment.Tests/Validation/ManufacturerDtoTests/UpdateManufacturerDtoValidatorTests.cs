using Features.Manufacturers.DTOs;
using Features.Manufacturers.Validation;
using FluentValidation.TestHelper;

namespace _66bit_assignment.Tests.Validation.ManufacturerDtoTests;

public class UpdateManufacturerDtoValidatorTests
{
    private readonly UpdateManufacturerDtoValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_Id_Is_Empty()
    {
        var dto = new UpdateManufacturerDto
        {
            Id = Guid.Empty
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        var dto = new UpdateManufacturerDto
        {
            Name = ""
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_Not_Have_Errors_For_Valid_Model()
    {
        var dto = new UpdateManufacturerDto
        {
            Id = Guid.NewGuid(),
            Name = "Samsung",
            Description = "Electronics"
        };

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }
}