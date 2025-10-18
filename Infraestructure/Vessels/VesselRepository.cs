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
                .Where(v => EF.Functions.Like(v.Name.Value, $"%{name.Trim()}%"))
                .Include(v => v.VesselType)
                .Include(v => v.Owner)
                .ToListAsync();
        }

        public async Task<List<Vessel>> GetByOperatorAsync(Guid operatorId)
        {
            return await _context.Vessels
                .Where(v => v.Owner.Id.AsGuid() == operatorId)
                .Include(v => v.VesselType)
                .Include(v => v.Owner)
                .ToListAsync();
        }

        // ✅ 4. Combined search (IMO + Name + Operator)
        public async Task<List<Vessel>> SearchAsync(string? imo, string? name, Guid? operatorId)
        {
            var query = _context.Vessels.AsQueryable();

            if (!string.IsNullOrWhiteSpace(imo))
                query = query.Where(v => EF.Functions.Like(v.IMO.Value, $"%{imo.Trim()}%"));

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(v => EF.Functions.Like(v.Name.Value, $"%{name.Trim()}%"));

            if (operatorId.HasValue)
                query = query.Where(v => v.Owner.Id.AsGuid() == operatorId.Value);

            return await query
                .Include(v => v.VesselType)
                .Include(v => v.Owner)
                .ToListAsync();
        }
    }
}
