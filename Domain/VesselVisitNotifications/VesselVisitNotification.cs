using System;
using System.Collections.Generic;
using DDDSample1.Domain.Shared;
using DDDSample1.Domain.Vessels;
using DDDSample1.Domain.ShippingAgentOrganization;
using System.Linq;

namespace DDDSample1.Domain.VesselVisitNotifications
{
    public class VesselVisitNotification : Entity<VesselVisitNotificationId>, IAggregateRoot
    {
        public Vessel Vessel { get; private set; }
        public ShippingAgentRepresentative SubmittedBy { get; private set; }
        public VisitStatus Status { get; private set; }
        public DateTime ETA { get; private set; }
        public DateTime ETD { get; private set; }
        public List<CargoManifest> CargoManifests { get; private set; }
        public List<CrewMember> CrewMembers { get; private set; }

        private VesselVisitNotification()
        {
        }

        public VesselVisitNotification(
            Vessel vessel,
            ShippingAgentRepresentative submittedBy,
            DateTime eta,
            DateTime etd,
            List<CargoManifest> cargoManifests,
            List<CrewMember> crewMembers)
        {
            if (vessel == null)
                throw new BusinessRuleValidationException("Vessel is required.");
            if (submittedBy == null)
                throw new BusinessRuleValidationException("Submitted by is required.");
            if (eta <= DateTime.Now)
                throw new BusinessRuleValidationException("ETA must be in the future.");
            if (etd < eta)
                throw new BusinessRuleValidationException("ETD must be after ETA.");
            if (cargoManifests == null || !cargoManifests.Any())
                throw new BusinessRuleValidationException("At least one cargo manifest is required.");

            Id = new VesselVisitNotificationId(Guid.NewGuid());
            Vessel = vessel;
            SubmittedBy = submittedBy;
            Status = VisitStatus.InProgress();
            ETA = eta;
            ETD = etd;
            CargoManifests = cargoManifests;
            CrewMembers = crewMembers ?? new List<CrewMember>();
        }
    
        public void Submit()
        {
            if (Status.Value != "InProgress")
                throw new BusinessRuleValidationException("Only in progress notifications can be submitted.");
            
            Status = VisitStatus.Submitted();
        }

        public void Approve()
        {
            if (Status.Value != "Submitted")
                throw new BusinessRuleValidationException("Only submitted notifications can be approved.");

            Status = VisitStatus.Approved();
        }

        public void Reject()
        {
            if (Status.Value != "Submitted")
                throw new BusinessRuleValidationException("Only submitted notifications can be rejected.");

            Status = VisitStatus.Rejected();
        }
    }
}