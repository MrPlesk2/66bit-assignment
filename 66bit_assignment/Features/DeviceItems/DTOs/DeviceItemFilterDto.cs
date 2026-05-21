namespace Features.DeviceItems.DTOs
{
    public class DeviceItemFilterDto
    {
        public Guid? ManufacturerId { get; set; }

        public Guid? DeviceTypeId { get; set; }

        public decimal? PriceFrom { get; set; }

        public decimal? PriceTo { get; set; }

        public string? Search { get; set; }
    }
}
