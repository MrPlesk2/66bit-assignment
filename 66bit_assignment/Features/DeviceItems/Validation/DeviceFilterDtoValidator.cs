using Features.DeviceItems.DTOs;
using FluentValidation;

namespace Features.DeviceItems.Validation
{
    public class DeviceFilterDtoValidator : AbstractValidator<DeviceItemFilterDto>
    {
        public DeviceFilterDtoValidator()
        {
            RuleFor(x => x.PriceFrom)
                .GreaterThanOrEqualTo(0)
                .When(x => x.PriceFrom.HasValue);

            RuleFor(x => x.PriceTo)
                .GreaterThanOrEqualTo(x => x.PriceFrom)
                .When(x => x.PriceFrom.HasValue && x.PriceTo.HasValue);

            RuleFor(x => x.Search)
                .MaximumLength(100);
        }
    }
}
