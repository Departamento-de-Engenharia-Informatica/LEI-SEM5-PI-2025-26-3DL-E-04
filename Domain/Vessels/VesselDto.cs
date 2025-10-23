using System;
using PortManagement.Domain.VesselTypes;

namespace PortManagement.Domain.Vessels
{
    public class VesselDto
    {
        public Guid Id { get; set; }
        public string IMO { get; set; }
        public string VesselName { get; set; }
        public Guid OwnerId { get; set; }
        public Guid VesselTypeId { get; set; }
    }
}
