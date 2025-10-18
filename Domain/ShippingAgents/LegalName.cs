using DDDSample1.Domain.Shared;

namespace DDDNetCore.Domain.ShippingAgents
{
    public class LegalName : IValueObject
    {
        public string Value { get; }

        public LegalName(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 100)
                throw new BusinessRuleValidationException("Legal name must be non-empty and up to 100 characters.");
            Value = value;
        }
    }
}