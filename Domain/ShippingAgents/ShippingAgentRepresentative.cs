
using DDDSample1.Domain.Shared;

namespace DDDNetCore.Domain.ShippingAgents
{
    public class ShippingAgentRepresentative : Entity<ShippingAgentRepresentativeId>
    {
        public RepName Name { get; private set; }
        public CitizenId CitizenId { get; private set; }
        public Nationality Nationality { get; private set; }
        public RepEmail Email { get; private set; }
        public RepPhone Phone { get; private set; }

        private ShippingAgentRepresentative() { }

        public ShippingAgentRepresentative(
            ShippingAgentRepresentativeId id,
            RepName name,
            CitizenId citizenId,
            Nationality nationality,
            RepEmail email,
            RepPhone phone)
        {
            Id = id ?? throw new BusinessRuleValidationException("Representative ID is required.");
            Name = name ?? throw new BusinessRuleValidationException("Name is required.");
            CitizenId = citizenId ?? throw new BusinessRuleValidationException("Citizen ID is required.");
            Nationality = nationality ?? throw new BusinessRuleValidationException("Nationality is required.");
            Email = email ?? throw new BusinessRuleValidationException("Email is required.");
            Phone = phone ?? throw new BusinessRuleValidationException("Phone is required.");
        }
    }

    public class ShippingAgentRepresentativeId : EntityId
    {
        public ShippingAgentRepresentativeId(string value) : base(value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new BusinessRuleValidationException("Representative ID must be non-empty.");
        }
        public override string AsString() => Value.ToString();
    }

    public class RepName : IValueObject
    {
        public string Value { get; }
        public RepName(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 100)
                throw new BusinessRuleValidationException("Name must be non-empty and up to 100 characters.");
            Value = value;
        }
    }

    public class CitizenId : IValueObject
    {
        public string Value { get; }
        public CitizenId(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 20)
                throw new BusinessRuleValidationException("Citizen ID must be non-empty and up to 20 characters.");
            Value = value;
        }
    }

    public class Nationality : IValueObject
    {
        public string Value { get; }
        public Nationality(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 50)
                throw new BusinessRuleValidationException("Nationality must be non-empty and up to 50 characters.");
            Value = value;
        }
    }

    public class RepEmail : IValueObject
    {
        public string Value { get; }
        public RepEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains("@") || value.Length > 100)
                throw new BusinessRuleValidationException("Email must be valid and up to 100 characters.");
            Value = value;
        }
    }

    public class RepPhone : IValueObject
    {
        public string Value { get; }
        public RepPhone(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 20)
                throw new BusinessRuleValidationException("Phone must be non-empty and up to 20 characters.");
            Value = value;
        }
    }
}