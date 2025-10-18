using System;
using System.Collections.Generic;
using PortManagement.Domain.Shared;
using PortManagement.Domain.VesselTypes; 

namespace PortManagement.Domain.Docks
{
    public class Dock : Entity<DockId>, IAggregateRoot
    {
        public string DockName { get; private set; }
        public string DockLocation { get; private set; }
        public double Depth { get; private set; }
        public double Length { get; private set; }
        public double MaxDraft { get; private set; }

        public List<VesselType> AllowedVesselTypes { get; private set; } = new();

        private Dock()
        {
            this.Active = true;
        }

        public Dock(string dockName, string dockLocation, double depth, double length, double maxDraft)
        {
            if (string.IsNullOrWhiteSpace(dockName))
                throw new BusinessRuleValidationException("Dock name is required.");

            if (string.IsNullOrWhiteSpace(dockLocation))
                throw new BusinessRuleValidationException("Dock location is required.");

            if (depth <= 0 || length <= 0 || maxDraft <= 0)
                throw new BusinessRuleValidationException("Depth, length, and max draft must be positive values.");

            this.Id = new DockId(Guid.NewGuid());
            this.DockName = dockName;
            this.DockLocation = dockLocation;
            this.Depth = depth;
            this.Length = length;
            this.MaxDraft = maxDraft;
            this.Active = true;
        }

        public void UpdateDock(string? dockName, string? dockLocation, double? depth, double? length, double? maxDraft)
        {
            if (!this.Active)
                throw new BusinessRuleValidationException("Cannot update an inactive dock.");

            if (dockName != null)
                this.DockName = dockName;

            if (dockLocation != null)
                this.DockLocation = dockLocation;

            if (depth.HasValue && depth.Value > 0)
                this.Depth = depth.Value;

            if (length.HasValue && length.Value > 0)
                this.Length = length.Value;

            if (maxDraft.HasValue && maxDraft.Value > 0)
                this.MaxDraft = maxDraft.Value;
        }


        public void AllowVesselType(VesselType vesselType)
        {
            if (!this.AllowedVesselTypes.Contains(vesselType))
                this.AllowedVesselTypes.Add(vesselType);
        }

    }
}
