namespace Features.DeviceTypes.DTOs
{
    public class UpdateDeviceTypeDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
