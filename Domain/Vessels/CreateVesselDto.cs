using System;

namespace PortManagement.Domain.Vessels
{
    public class CreateVesselDto
    {
        public string IMO { get; set; }
        public string VesselName { get; set; }
        public Guid VesselTypeId { get; set; }
        public Guid OwnerId { get; set; }

        public CreateVesselDto(string imo, string vesselName, Guid vesselTypeId, Guid ownerId)
        {
            IMO = imo;
            VesselName = vesselName;
            VesselTypeId = vesselTypeId;
            OwnerId = ownerId;
        }
    }
}
