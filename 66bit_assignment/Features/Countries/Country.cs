using Core.Domain;
using Features.DeviceItems;

namespace Features.Countries
{
    public class Country : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<DeviceItem> DeviceItems { get; set; }
            = new List<DeviceItem>();
    }
}
