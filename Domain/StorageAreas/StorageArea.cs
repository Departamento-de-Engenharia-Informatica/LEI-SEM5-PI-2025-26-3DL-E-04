using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.StorageAreas
{
    public class StorageArea : Entity<StorageAreaId>, IAggregateRoot
    {
        public string Type { get; private set; }
        public string Location { get; private set; }
        public int MaxCapacityTEU { get; private set; }
        public int CurrentOccupancyTEU { get; private set; }
        public double DistanceToDock { get; private set; }

        private StorageArea() { } //empty for the EF core

        public StorageArea(string type, string location, int maxCapacityTEU, int currentOccupancyTEU, double distanceToDock)
        {
            this.Id = new StorageAreaId(Guid.NewGuid());
            this.Type = type;
            this.Location = location;
            this.MaxCapacityTEU = maxCapacityTEU;
            this.CurrentOccupancyTEU = currentOccupancyTEU;
            this.DistanceToDock = distanceToDock;
        }

        public void UpdateOccupancy(int newOccupancy)
        {
            if (newOccupancy > MaxCapacityTEU)
                throw new BusinessRuleValidationException("Current occupancy cannot exceed maximum capacity.");

            this.CurrentOccupancyTEU = newOccupancy;
        }
    }
}
