using Features.Manufacturers.DTOs;
using FluentValidation;

namespace Features.Manufacturers.Validation
{
    public class UpdateManufacturerDtoValidator : AbstractValidator<UpdateManufacturerDto>
    {
        public UpdateManufacturerDtoValidator()
        {
            RuleFor(x => x.Id).NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
