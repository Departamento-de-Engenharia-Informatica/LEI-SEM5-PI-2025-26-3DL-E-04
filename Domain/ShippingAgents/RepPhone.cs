using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.ShippingAgents
{
    public class RepPhone : IValueObject
    {
        public string Value { get; }

        private RepPhone() { } 

        public RepPhone(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 20)
                throw new BusinessRuleValidationException("Phone must be non-empty and up to 20 characters.");
            Value = value;
        }
    }
}