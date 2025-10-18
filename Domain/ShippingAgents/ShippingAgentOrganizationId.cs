using DDDSample1.Domain.Shared;

namespace DDDNetCore.Domain.ShippingAgents
{
    public class ShippingAgentOrganizationId : EntityId
    {
        public ShippingAgentOrganizationId(string value) : base(value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new BusinessRuleValidationException("Organization ID must be non-empty.");
        }

        public override string AsString() => Value.ToString();

        protected override object createFromString(string text)
        {
            return new ShippingAgentOrganizationId(text);
        }
    }
}