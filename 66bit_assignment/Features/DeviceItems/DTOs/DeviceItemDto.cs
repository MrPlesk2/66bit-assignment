namespace Features.DeviceItems.DTOs
{
    public class DeviceItemDto
    {
        public Guid Id { get; set; }

        public string Model { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public Guid ManufacturerId { get; set; }

        public string ManufacturerName { get; set; } = string.Empty;

        public Guid DeviceTypeId { get; set; }

        public string DeviceTypeName { get; set; } = string.Empty;

        public Guid CountryId { get; set; }

        public string CountryName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
