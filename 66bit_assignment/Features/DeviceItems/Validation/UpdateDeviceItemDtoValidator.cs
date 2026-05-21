using Features.DeviceItems.DTOs;
using FluentValidation;

namespace Features.DeviceItems.Validation
{
    public class UpdateDeviceItemDtoValidator : AbstractValidator<UpdateDeviceItemDto>
    {
        public UpdateDeviceItemDtoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Model)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .LessThan(1_000_000);

            RuleFor(x => x.ManufacturerId).NotEmpty();
            RuleFor(x => x.DeviceTypeId).NotEmpty();
            RuleFor(x => x.CountryId).NotEmpty();
        }
    }
}
