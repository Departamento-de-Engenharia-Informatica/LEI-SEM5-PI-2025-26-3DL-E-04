using PortManagement.Models

public class DockCreateDto
{
    public string DockName { get; set; }
    public string Location { get; set; }
    public double Depth { get; set; }
    public double Length { get; set; }
    public double MaxDraft { get; set; }
    public List<Guid> AllowedVesselTypeIds { get; set; } = new List<Guid>();
}


public class Dock 
{
    public Guid ID { get; private set; }
    public string DockName { get; private set; }

    public double Depth { get; private set; }
    public double Length { get; private set; }
    public double MaxDraft { get; private set; }

    public List<VesselType> AllowedVesselTypes { get; private set; } = new List<VesselType>();   // validation on the service layer cause database cannot be accessed from here

    public Dock(string name, string location, double length, double depth, double maxDraft)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Dock name cannot be empty.");
        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Location cannot be empty.");
        if (length <= 0 || depth <= 0 || maxDraft <= 0)
            throw new ArgumentException("Physical characteristics must be positive.");

        Id = Guid.NewGuid();
        DockName = name;
        Location = location;
        Length = length;
        Depth = depth;
        MaxDraft = maxDraft;
    }


    public void UpdateDock(
        string? newName = null,
        string? newLocation = null,
        double? newLength = null,
        double? newDepth = null,
        double? newMaxDraft = null)
    {
        if (newName != null)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Dock name cannot be empty.");
            DockName = newName;
        }

        if (newLocation != null)
        {
            if (string.IsNullOrWhiteSpace(newLocation))
                throw new ArgumentException("Location cannot be empty.");
            Location = newLocation;
        }

        if (newLength.HasValue)
        {
            if (newLength.Value <= 0)
                throw new ArgumentException("Length must be positive.");
            Length = newLength.Value;
        }

        if (newDepth.HasValue)
        {
            if (newDepth.Value <= 0)
                throw new ArgumentException("Depth must be positive.");
            Depth = newDepth.Value;
        }

        if (newMaxDraft.HasValue)
        {
            if (newMaxDraft.Value <= 0)
                throw new ArgumentException("Max draft must be positive.");
            MaxDraft = newMaxDraft.Value;
        }
    }

}