using Core.Domain;
using Features.DeviceItems;

namespace Features.DeviceTypes
{
    public class DeviceType : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ICollection<DeviceItem> DeviceItems { get; set; }
            = new List<DeviceItem>();
    }
}
