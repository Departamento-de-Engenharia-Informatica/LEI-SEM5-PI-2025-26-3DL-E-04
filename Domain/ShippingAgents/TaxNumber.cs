using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.ShippingAgents
{
    public class TaxNumber : IValueObject
    {
        public string Value { get; }

        public TaxNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 20)
                throw new BusinessRuleValidationException("Tax number must be non-empty and up to 20 characters.");
            Value = value;
        }
    }
}