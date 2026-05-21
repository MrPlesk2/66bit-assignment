using Core.Domain;
using Features.DeviceItems;

namespace Features.Manufacturers
{
    public class Manufacturer : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ICollection<DeviceItem> DeviceItems { get; set; }
        = new List<DeviceItem>();
    }
}
