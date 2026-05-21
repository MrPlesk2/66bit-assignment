namespace Features.DeviceItems
{
    public class DeviceItemQueryModel
    {
        public Guid? ManufacturerId { get; set; }
        public Guid? DeviceTypeId { get; set; }
        public Guid? CountryId { get; set; }
        public decimal? PriceFrom { get; set; }
        public decimal? PriceTo { get; set; }
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}