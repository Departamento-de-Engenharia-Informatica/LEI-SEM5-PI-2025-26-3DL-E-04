using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.ShippingAgents
{
    public class AlternativeName : IValueObject
    {
        public string Value { get; }

        private AlternativeName() { }

        public AlternativeName(string value)
        {
            if (value != null && (value.Length == 0 || value.Length > 50))
                throw new BusinessRuleValidationException("Alternative name must be up to 50 characters if provided.");
            Value = value;
        }
    }
}