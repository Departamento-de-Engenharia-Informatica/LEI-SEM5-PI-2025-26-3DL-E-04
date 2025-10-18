using DDDSample1.Domain.Shared;

namespace DDDNetCore.Domain.Docks
{
    public class Length : IValueObject
    {
        public double Value { get; }

        public Length(string value)
        {
           if (value <= 0) // upper limit?
                throw new BusinessRuleValidationException("Dock length must be greater than 0.");
            Value = value;
        }
    }
}