namespace PortManagement.Models
{
    public class StorageArea
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Location { get; set; }
        public int MaxCapacity { get; set; }
        public int Occupancy { get; set; }
        public double DistanceToDock { get; set; }
    }
}
