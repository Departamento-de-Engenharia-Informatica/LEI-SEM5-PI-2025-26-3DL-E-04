using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.StorageAreas
{
    public class MaxCapacity : IValueObject
    {
        public int Value { get; private set; }

        private MaxCapacity() { }

        public MaxCapacity(int value)
        {
            if (value <= 0)
                throw new BusinessRuleValidationException("Max capacity must be positive.");
            Value = value;
        }
    }
}
