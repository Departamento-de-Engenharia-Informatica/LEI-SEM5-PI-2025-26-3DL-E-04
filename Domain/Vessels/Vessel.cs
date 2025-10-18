using System;
using PortManagement.Domain.Shared;
using PortManagement.Domain.VesselTypes;
using PortManagement.Domain.ShippingAgentOrganization;

namespace PortManagement.Domain.Vessels
{
    public class Vessel : Entity<VesselId>, IAggregateRoot
    {
        public string IMO { get; private set; }
        public string VesselName { get; private set; }
        public VesselType VesselType { get; private set; }
        public ShippingAgentOrganization Owner { get; private set; } // Simplified for now

        private Vessel() { } // EF Core needs this

        public Vessel(string imo, string vesselName, VesselType vesselType, ShippingAgentOrganization owner)
        {
            ValidateInputs(imo, vesselName);

            Id = new VesselId(Guid.NewGuid());
            IMO = imo;
            VesselName = vesselName;
            VesselType = vesselType;
            Owner = owner;
        }
    
        public void UpdateVessel(string? vesselName, ShippingAgentOrganization? owner)
        {
            if (!string.IsNullOrWhiteSpace(vesselName))
                VesselName = vesselName;

            if (owner != null)
                Owner = owner;
        }

        private void ValidateInputs(string imo, string vesselName)
        {
            if (string.IsNullOrWhiteSpace(imo))
                throw new BusinessRuleValidationException("IMO number cannot be empty.");
            if (imo.Length != 7 || !long.TryParse(imo, out _))
                throw new BusinessRuleValidationException("IMO must consist of exactly 7 digits.");

            if (string.IsNullOrWhiteSpace(vesselName))
                throw new BusinessRuleValidationException("Vessel name cannot be empty.");
        }
    }
}
