using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PortManagement.Domain.Vessels;
using PortManagement.Domain.Shared;

namespace PortManagement.Infrastructure.Vessels
{
    public class VesselRepository : BaseRepository<Vessel, VesselId>, IVesselRepository
    {
        private readonly PortManagementDbContext _context;

        public VesselRepository(PortManagementDbContext context) : base(context.Vessels)
        {
            _context = context;
        }

        public async Task<Vessel> GetByIMOAsync(string imo)
        {
            return await _context.Vessels
                .Include(v => v.VesselType)
                .Include(v => v.Owner)
                .FirstOrDefaultAsync(v => v.IMO == imo);
        }

        public async Task<List<Vessel>> GetByTypeAsync(Guid vesselTypeId)
        {
            return await _context.Vessels
                .Where(v => v.VesselType.Id.AsGuid() == vesselTypeId)
                .Include(v => v.VesselType)
                .Include(v => v.Owner)
                .ToListAsync();
        }

        // New: Search vessels by optional filters combined
        public async Task<List<Vessel>> SearchAsync(string? imo, Guid? vesselTypeId, Guid? ownerId)
        {
            var query = _context.Vessels.AsQueryable();

            if (!string.IsNullOrWhiteSpace(imo))
            {
                query = query.Where(v => EF.Functions.Like(v.IMO, $"%{imo.Trim()}%"));
            }

            if (vesselTypeId.HasValue)
            {
                query = query.Where(v => v.VesselType.Id.AsGuid() == vesselTypeId.Value);
            }

            if (ownerId.HasValue)
            {
                query = query.Where(v => v.Owner.Id.AsGuid() == ownerId.Value);
            }

            return await query
                .Include(v => v.VesselType)
                .Include(v => v.Owner)
                .ToListAsync();
        }
    }
}
