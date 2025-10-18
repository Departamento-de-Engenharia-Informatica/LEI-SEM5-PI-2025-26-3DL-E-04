using DDDSample1.Domain.Shared;

namespace PortManagement.Domain.Docks
{
    public class MaxDraft : IValueObject
    {
        public double Value { get; }

        public MaxDraft(string value)
        {
           if (value <= 0) // upper limit?
                throw new BusinessRuleValidationException("Dock maximum draft must be greater than 0.");
            Value = value;
        }
    }
}