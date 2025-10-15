using System.ComponentModel.DataAnnotations;


using PortManagement.Models

public class CreateDockDto
{
    [Required(ErrorMessage = "Dock name is required.")]
    public string DockName { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    public string Location { get; set; }

    [Range(0.1, double.MaxValue, ErrorMessage = "Depth must be positive.")]
    public double Depth { get; set; }

    [Range(0.1, double.MaxValue, ErrorMessage = "Length must be positive.")]
    public double Length { get; set; }

    [Range(0.1, double.MaxValue, ErrorMessage = "MaxDraft must be positive.")]
    public double MaxDraft { get; set; }

    public List<Guid>  AllowedVesselTypes { get; set; } = new List<VesselType>();
}

public class UpdateDockDto 
{       
    public string? DockName { get; set; } = null;
    public string? DockLocation { get; set; } = null;
    public double? Length { get; set; } = null;
    public double? Depth { get; set; } = null;
    public double? MaxDraft { get; set; } = null;
    public List<Guid>?  AllowedVesselTypes { get; set; } = new List<VesselType>();
}

public class DockDto
    {
        public Guid DockID { get; set; }
        public string DockName { get; set; }
        public string DockLocation { get; set; }
        public double Depth { get; set; }
        public double Length { get; set; }
        public double MaxDraft { get; set; }

        // A list of the vessel types allowed for this dock
        public List<VesselTypeDto> AllowedVesselTypes { get; set; } = new();
    }

public class Dock 
{
    public Guid DockID { get; private set; }
    public string DockName { get; private set; }
    public string DockLocation { get; private set; }
    public double Depth { get; private set; }
    public double Length { get; private set; }
    public double MaxDraft { get; private set; }

    public List<VesselType> AllowedVesselType { get; private set; } = new List<VesselType>();   // validation on the service layer cause database cannot be accessed from here

    public Dock(CreateDockDto dto)
    {
        ValidateInputs(dto.DockName, dto.Location, dto.Length, dto.Depth, dto.MaxDraft);

        DockID = Guid.NewGuid();
        DockName = dto.DockName;
        DockLocation = dto.Location;
        Length = dto.Length;
        Depth = dto.Depth;
        MaxDraft = dto.MaxDraft;
    }

    public void UpdateDock(UpdateDockDto dto)
    {
        ValidateInputs(dto.DockName, dto.DockLocation, dto.Length, dto.Depth, dto.MaxDraft);

        if (dto.DockName != null)
            DockName = dto.DockName;

        if (dto.DockLocation != null)
            DockLocation = dto.DockLocation;

        if (dto.Length.HasValue)
            Length = dto.Length.Value;

        if (dto.Depth.HasValue)
            Depth = dto.Depth.Value;

        if (dto.MaxDraft.HasValue)
            MaxDraft = dto.MaxDraft.Value;
    }

    private void ValidateInputs(string? name, string? location, double? length, double? depth, double? maxDraft)
    {
        if (name != null && string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Dock name cannot be empty.");

        if (location != null && string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Location cannot be empty.");

        if (length.HasValue && length <= 0)
            throw new ArgumentException("Length must be positive.");

        if (depth.HasValue && depth <= 0)
            throw new ArgumentException("Depth must be positive.");

        if (maxDraft.HasValue && maxDraft <= 0)
            throw new ArgumentException("Max draft must be positive.");

        // If you want to enforce mandatory parameters in constructor (non-null), you can do that here:
        if (name == null)
            throw new ArgumentException("Dock name is required.");

        if (location == null)
            throw new ArgumentException("Location is required.");

        if (!length.HasValue || !depth.HasValue || !maxDraft.HasValue)
            throw new ArgumentException("Physical characteristics are required.");
    }
}