using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DDDSample1.Domain.VesselVisitNotifications;
using DDDSample1.Domain.Shared;
using DDDSample1.Infrastructure;

namespace DDDSample1.Infrastructure.VesselVisitNotifications
{
    public class VesselVisitNotificationRepository : BaseRepository<VesselVisitNotification, VesselVisitNotificationId>, IVesselVisitNotificationRepository
    {
        private readonly DDDSample1DbContext _context;

        public VesselVisitNotificationRepository(DDDSample1DbContext context) : base(context.VesselVisitNotifications)
        {
            this._context = context;
        }

        public async Task<List<VesselVisitNotification>> GetAllNotificationsAsync()
        {
            return await _context.VesselVisitNotifications
            .Include(d => d.SubmittedBy)
            .ToListAsync();
        }

        public async Task<VesselVisitNotification> GetNotificationByIdAsync(VesselVisitNotificationId id)
        {
            return await _context.VesselVisitNotifications
            .Include(d => d.SubmittedBy)
            .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<VesselVisitNotification>> GetByVesselIdAsync(Guid vesselId)
        {
            return await _context.VesselVisitNotifications
                .Where(vvn => vvn.Vessel.Id.AsGuid() == vesselId)
                .Include(vvn => vvn.Vessel)
                .Include(vvn => vvn.SubmittedBy)
                .ToListAsync();
        }

        public async Task<List<VesselVisitNotification>> GetByStatusAsync(string status)
        {
            return await _context.VesselVisitNotifications
                .Where(vvn => vvn.Status.Value == status)
                .Include(vvn => vvn.Vessel)
                .Include(vvn => vvn.SubmittedBy)
                .ToListAsync();
        }

        public async Task<List<VesselVisitNotification>> GetBySubmittedByIdAsync(Guid submittedById)
        {
            return await _context.VesselVisitNotifications
                .Where(vvn => vvn.SubmittedBy.Id.AsGuid() == submittedById)
                .Include(vvn => vvn.Vessel)
                .Include(vvn => vvn.SubmittedBy)
                .ToListAsync();
        }
    }
}