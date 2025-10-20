using System;
using DDDSample.Domain.Shared; // (Asumo que tienes un ValueObject base)

namespace DDDSample.Domain.Qualifications
{
    public class QualificationId : ValueObject
    {
        public Guid Value { get; private set; }

        public QualificationId(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("Qualification ID cannot be empty.", nameof(value));
            
            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}