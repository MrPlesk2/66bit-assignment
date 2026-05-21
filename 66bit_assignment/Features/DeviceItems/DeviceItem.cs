using Core.Domain;
using Features.Countries;
using Features.DeviceTypes;
using Features.Manufacturers;

namespace Features.DeviceItems
{
    public class DeviceItem : BaseEntity
    {
        public string Model { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public Guid ManufacturerId { get; set; }

        public Manufacturer Manufacturer { get; set; } = default!;

        public Guid DeviceTypeId { get; set; }

        public DeviceType DeviceType { get; set; } = default!;

        public Guid CountryId { get; set; }

        public Country Country { get; set; } = default!;
    }
}
