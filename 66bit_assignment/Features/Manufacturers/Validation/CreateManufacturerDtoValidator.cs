using Features.Manufacturers.DTOs;
using FluentValidation;

namespace Features.Manufacturers.Validation
{
    public class CreateManufacturerDtoValidator : AbstractValidator<CreateManufacturerDto>
    {
        public CreateManufacturerDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
