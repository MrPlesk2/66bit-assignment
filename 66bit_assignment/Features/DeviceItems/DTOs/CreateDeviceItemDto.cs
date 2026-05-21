namespace Features.DeviceItems.DTOs
{
    public class CreateDeviceItemDto
    {
        public string Model { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public Guid ManufacturerId { get; set; }

        public Guid DeviceTypeId { get; set; }

        public Guid CountryId { get; set; }
    }
}
