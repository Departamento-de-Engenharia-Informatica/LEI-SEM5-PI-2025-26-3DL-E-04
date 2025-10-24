using DDDSample1.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.VesselVisitNotifications
{
    public interface IVesselVisitNotificationRepository : IRepository<VesselVisitNotification, VesselVisitNotificationId>
    {
        Task<List<VesselVisitNotificationDto>> GetByVesselIdAsync(Guid vesselId);
        Task<List<VesselVisitNotificationDto>> GetByStatusAsync(string status);
        Task<List<VesselVisitNotificationDto>> GetBySubmittedByIdAsync(Guid submittedById);
        Task<List<VesselVisitNotificationDto>> GetAllNotificationAsync();
        Task<VesselVisitNotificationDto> GetNtoficationById(VesselVisitNotificationId id);
    }
}