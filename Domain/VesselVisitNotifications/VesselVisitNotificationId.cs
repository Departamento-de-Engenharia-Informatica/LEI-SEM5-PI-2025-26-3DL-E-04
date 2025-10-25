using System;
using DDDSample.Domain.Shared; // (Asumo que tienes un ValueObject base)

namespace DDDSample.Domain.VesselVisitNotifications
{
    // Value Object para el ID
    public class VesselVisitNotificationId : ValueObject
    {
        public Guid Value { get; private set; }

        public VesselVisitNotificationId(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("Notification ID cannot be empty.", nameof(value));
            
            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}