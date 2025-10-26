using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.ShippingAgents
{
    public class Nationality : IValueObject
    {
        public string Value { get; }

        private Nationality() { } 

        public Nationality(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 50)
                throw new BusinessRuleValidationException("Nationality must be non-empty and up to 50 characters.");
            Value = value;
        }
    }
}