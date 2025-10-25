using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.StorageAreas
{
    public class StorageArea : Entity<StorageAreaId>, IAggregateRoot
    {
        public StorageAreaType Type { get; private set; }
        public StorageAreaLocation Location { get; private set; }
        public MaxCapacity MaxCapacity { get; private set; }
        public CurrentOccupancy CurrentOccupancy { get; private set; }
        public DistanceToDock DistanceToDock { get; private set; }

        private StorageArea() { }

        public StorageArea(StorageAreaType type, StorageAreaLocation location, MaxCapacity maxCapacity, CurrentOccupancy currentOccupancy, DistanceToDock distanceToDock)
        {
            this.Id = new StorageAreaId(Guid.NewGuid());
            this.Type = type;
            this.Location = location;
            this.MaxCapacity = maxCapacity;
            this.CurrentOccupancy = currentOccupancy;
            this.DistanceToDock = distanceToDock;
        }

        public void UpdateOccupancy(CurrentOccupancy newOccupancy)
        {
            if (newOccupancy.Value > MaxCapacity.Value)
                throw new BusinessRuleValidationException("Current occupancy cannot exceed maximum capacity.");

            this.CurrentOccupancy = newOccupancy;
        }
    }
}
