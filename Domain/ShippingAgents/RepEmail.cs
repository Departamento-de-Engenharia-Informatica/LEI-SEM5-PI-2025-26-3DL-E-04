using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.ShippingAgents
{
    public class RepEmail : IValueObject
    {
        public string Value { get; }

        private RepEmail() { } 
        public RepEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains("@") || value.Length > 100)
                throw new BusinessRuleValidationException("Email must be valid and up to 100 characters.");
            Value = value;
        }
    }
}