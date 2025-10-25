using DDDSample.Domain.Shared;

namespace DDDSample.Domain.StaffMembers
{
    public class MecanographicNumber : ValueObject
    {
        public string Value { get; private set; }

        public MecanographicNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Mecanographic number cannot be empty.", nameof(value));
            
            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}