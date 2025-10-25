using System.Threading.Tasks;
using DDDSample.Domain.Shared;

namespace DDDSample.Domain.VesselVisitNotifications
{
    public interface IVesselVisitNotificationRepository : IRepository<VesselVisitNotification, VesselVisitNotificationId>
    {
        // (IRepository ya nos da Add, GetByIdAsync, etc.)
        // Aquí puedes añadir métodos específicos si los necesitas,
        // pero para esta US, GetByIdAsync y Update (implícito en UnitOfWork) son suficientes.
    }
}