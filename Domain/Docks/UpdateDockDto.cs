using System;
using System.Collections.Generic;

namespace PortManagement.Models
{
    public class UpdateDockDto 
    {       
        public string? DockName { get; set; }
        public string? DockLocation { get; set; }
        public double? Length { get; set; }
        public double? Depth { get; set; }
        public double? MaxDraft { get; set; }
        public List<Guid>? AllowedVesselTypes { get; set; } = new List<Guid>();
    }
}
