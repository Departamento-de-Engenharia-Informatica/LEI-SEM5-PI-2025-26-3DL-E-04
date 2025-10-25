using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.ShippingAgents
{
    public class Address : IValueObject
    {
        public string Value { get; }

        public Address(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 200)
                throw new BusinessRuleValidationException("Address must be non-empty and up to 200 characters.");
            Value = value;
        }
    }
}