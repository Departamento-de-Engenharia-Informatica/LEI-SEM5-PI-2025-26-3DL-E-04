using System;
using DDDSample.Domain.Shared;

namespace DDDSample.Domain.StaffMembers
{
    public class StaffMemberId : ValueObject
    {
        public Guid Value { get; private set; }

        public StaffMemberId(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("StaffMember ID cannot be empty.", nameof(value));
            
            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}