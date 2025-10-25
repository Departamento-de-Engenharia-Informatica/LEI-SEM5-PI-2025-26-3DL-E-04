using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.StorageAreas
{
    public class CurrentOccupancy : IValueObject
    {
        public int Value { get; private set; }

        private CurrentOccupancy() { }

        public CurrentOccupancy(int value)
        {
            if (value < 0)
                throw new BusinessRuleValidationException("Occupancy cannot be negative.");
            Value = value;
        }
    }
}
