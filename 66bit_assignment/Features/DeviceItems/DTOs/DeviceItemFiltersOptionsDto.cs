using Core.Shared.DTOs;

namespace Features.DeviceItems.DTOs
{
    public class DeviceItemFiltersOptionsDto
    {
        public List<LookupDto> Manufacturers { get; set; } = [];

        public List<LookupDto> DeviceTypes { get; set; } = [];
    }
}
