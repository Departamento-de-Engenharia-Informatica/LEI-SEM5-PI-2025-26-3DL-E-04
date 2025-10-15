using Microsoft.EntityFrameworkCore;

using PortManagement.Models;
using PortManagement.Exceptions;

namespace PortManagement.Services
{
    public class DockService
    {
        private readonly PortManagementContext _context;

        public DockService(PortManagementContext context)
        {
        _context = context;
    }

    public async Task<Dock> AddDockAsync(CreateDockDto dto)
    {
        var vesselTypes = await ValidateAndGetVesselTypesAsync(dto.AllowedVesselTypes);

        var dock = new Dock(dto)
        {
            AllowedVesselTypes = vesselTypes
        };

        _context.Docks.Add(dock);
        await _context.SaveChangesAsync();

        return dock;
    }

    // Update existing dock
    public async Task<Dock?> UpdateDockAsync(Guid id, UpdateDockDto dto)
    {
        var dock = await _context.Docks
            .Include(d => d.AllowedVesselTypes)
            .FirstOrDefaultAsync(d => d.DockID == id);

        if (dock == null)
            return null;

        dock.UpdateDock(dto);

        if (dto.AllowedVesselTypes != null)
        {
            var vesselTypes = await ValidateAndGetVesselTypesAsync(dto.AllowedVesselTypes);
            dock.AllowedVesselTypes = vesselTypes;

            // dock.AllowedVesselTypes.Clear();
            // foreach (var vt in vesselTypes)
            // {
            //     dock.AllowedVesselTypes.Add(vt);
            // }
        }

        await _context.SaveChangesAsync();
        return dock;
    }

    private async Task<List<VesselType>> ValidateAndGetVesselTypesAsync(List<Guid> typeIds)
        {
            if (typeIds == null || !typeIds.Any())
                return new List<VesselType>();

            var vesselTypes = await _context.VesselTypes
                .Where(v => typeIds.Contains(v.TypeId))
                .ToListAsync();

            var foundIds = vesselTypes.Select(v => v.TypeId).ToHashSet();
            var invalidIds = typeIds.Where(id => !foundIds.Contains(id)).ToList();

            if (invalidIds.Any())
                throw new ArgumentException($"Invalid vessel type IDs: {string.Join(", ", invalidIds)}");

            return vesselTypes;
        }

        //???
        // public async Task<List<Dock>> SearchDocksAsync(string? name, string? location, Guid? vesselTypeId)
        // {
        //     var query = _context.Docks
        //         .Include(d => d.AllowedVesselTypes)
        //         .AsQueryable();

        //     if (!string.IsNullOrEmpty(name))
        //         query = query.Where(d => d.DockName.Contains(name));

        //     if (!string.IsNullOrEmpty(location))
        //         query = query.Where(d => d.Location.Contains(location));

        //     if (vesselTypeId.HasValue)
        //         query = query.Where(d => d.AllowedVesselTypes.Any(v => v.Id == vesselTypeId.Value));

        //     return await query.ToListAsync();
        // }
    }
}
