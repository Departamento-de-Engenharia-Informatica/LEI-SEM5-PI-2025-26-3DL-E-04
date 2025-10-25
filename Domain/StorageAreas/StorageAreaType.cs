using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.StorageAreas
{
    public class StorageAreaType : IValueObject
    {
        public string Value { get; private set; }

        private StorageAreaType() { }

        public StorageAreaType(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new BusinessRuleValidationException("Storage area type cannot be empty.");

            Value = value;
        }
    }
}
