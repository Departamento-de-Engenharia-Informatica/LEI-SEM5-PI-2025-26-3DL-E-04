using System.Threading.Tasks;
using DDDSample.Domain.VesselVisitNotifications;
using DDDSample.Infrastructure.Shared;

namespace DDDSample.Infrastructure.VesselVisitNotifications
{
    // (Asumo que tienes un BaseRepository, si no, impleméntalo directamente)
    public class VesselVisitNotificationRepository : BaseRepository<VesselVisitNotification, VesselVisitNotificationId>, IVesselVisitNotificationRepository
    {
        public VesselVisitNotificationRepository(PortManagementContext context) : base(context.VesselVisitNotifications)
        {
        }
    }
}