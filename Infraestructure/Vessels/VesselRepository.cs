using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DDDSample1.Domain.Vessels;
using DDDSample1.Domain.Shared;

namespace DDDSample1.Infrastructure.Vessels
{
    public class VesselRepository : BaseRepository<Vessel, VesselId>, IVesselRepository
    {
        private readonly DDDSample1DbContext _context;

        public VesselRepository(DDDSample1DbContext context) : base(context.Vessels)
        {
            _context = context;
        }

        public async Task<Vessel?> GetByIMOAsync(string imo)
        {
            if (string.IsNullOrWhiteSpace(imo))
                return null;

            return await _context.Vessels
                .Include(v => v.VesselType)
                .Include(v => v.Owner)
                .FirstOrDefaultAsync(v => v.IMO.Value == imo.Trim());
        }

        public async Task<List<Vessel>> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<Vessel>();

            return await _context.Vessels
                .Where(v => EF.Functions.Like(v.VesselName.Value, $"%{name.Trim()}%"))
                .Include(v => v.VesselType)
                .Include(v => v.Owner)
                .ToListAsync();
        }

        public async Task<List<Vessel>> GetByOwnerAsync(Guid ownerId)
        {
            return await _context.Vessels
                .Where(v => v.Owner.Id.AsGuid() == ownerId)
                .Include(v => v.VesselType)
                .Include(v => v.Owner)
                .ToListAsync();
        }
        public async Task<List<Vessel>> SearchAsync(string? imo, string? name, Guid? ownerId)
        {
            var query = _context.Vessels.AsQueryable();

            if (!string.IsNullOrWhiteSpace(imo))
                query = query.Where(v => EF.Functions.Like(v.IMO.Value, $"%{imo.Trim()}%"));

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(v => EF.Functions.Like(v.VesselName.Value, $"%{name.Trim()}%"));

            if (ownerId.HasValue)
                query = query.Where(v => v.Owner.Id.AsGuid() == ownerId.Value);

            return await query
                .Include(v => v.VesselType)
                .Include(v => v.Owner)
                .ToListAsync();
        }
    }
}
