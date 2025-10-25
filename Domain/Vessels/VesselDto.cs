using System;
using PortManagement.Domain.VesselTypes;

namespace PortManagement.Domain.Vessels
{
    public class VesselDto
    {
        public Guid Id { get; set; }
        public string IMO { get; set; }
        public string VesselName { get; set; }
        public ShippingAgentOrganizationDto Owner { get; set; }
        public VesselTypeDto VesselType { get; set; }
    }
}
