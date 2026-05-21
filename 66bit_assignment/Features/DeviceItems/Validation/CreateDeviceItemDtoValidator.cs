using FluentValidation;
using Features.DeviceItems.DTOs;

namespace Features.DeviceItems.Validation
{
    public class CreateDeviceItemDtoValidator : AbstractValidator<CreateDeviceItemDto>
    {
        public CreateDeviceItemDtoValidator()
        {
            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Model is required")
                .MaximumLength(100);

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0")
                .LessThan(1_000_000);

            RuleFor(x => x.ManufacturerId)
                .NotEmpty();

            RuleFor(x => x.DeviceTypeId)
                .NotEmpty();

            RuleFor(x => x.CountryId)
                .NotEmpty();
        }
    }
}
