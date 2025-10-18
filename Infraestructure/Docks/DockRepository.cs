using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PortManagement.Domain.Docks;
using PortManagement.Domain.VesselTypes;

namespace PortManagement.Infrastructure.Docks
{
    public class DockRepository : BaseRepository<Dock, DockId>, IDockRepository
    {
        private readonly PortManagementDbContext _context;

        public DockRepository(PortManagementDbContext context) : base(context.Docks)
        {
            _context = context;
        }

        public async Task<List<Dock>> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<Dock>();

            return await _context.Docks
                .Where(d => EF.Functions.Like(d.DockName, $"%{name.Trim()}%"))
                .Include(d => d.AllowedVesselTypes)
                .ToListAsync();
        }

        public async Task<List<Dock>> GetByLocationAsync(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
                return new List<Dock>();

            return await _context.Docks
                .Where(d => EF.Functions.Like(d.DockLocation, $"%{location.Trim()}%"))
                .Include(d => d.AllowedVesselTypes)
                .ToListAsync();
        }

        public async Task<List<Dock>> GetByVesselTypeAsync(Guid vesselTypeId)
        {
            return await _context.Docks
                .Where(d => d.AllowedVesselTypes.Any(vt => vt.Id.AsGuid() == vesselTypeId))
                .Include(d => d.AllowedVesselTypes)
                .ToListAsync();
        }

        // Combine filters in one method
        public async Task<List<Dock>> SearchAsync(string? name, string? location, Guid? vesselTypeId)
        {
            var query = _context.Docks.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(d => EF.Functions.Like(d.DockName, $"%{name.Trim()}%"));

            if (!string.IsNullOrWhiteSpace(location))
                query = query.Where(d => EF.Functions.Like(d.DockLocation, $"%{location.Trim()}%"));

            if (vesselTypeId.HasValue)
                query = query.Where(d => d.AllowedVesselTypes.Any(vt => vt.Id.AsGuid() == vesselTypeId.Value));

            return await query
                .Include(d => d.AllowedVesselTypes)
            .ToListAsync();
        }
    }
}
