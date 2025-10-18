using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PortManagement.Domain.Shared;
using PortManagement.Domain.VesselTypes;

namespace PortManagement.Domain.Docks
{
    public class DockService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDockRepository _dockRepository;
        private readonly IVesselTypeRepository _vesselTypeRepository;

        public DockService(
            IUnitOfWork unitOfWork,
            IDockRepository dockRepository,
            IVesselTypeRepository vesselTypeRepository)
        {
            _unitOfWork = unitOfWork;
            _dockRepository = dockRepository;
            _vesselTypeRepository = vesselTypeRepository;
        }

        // Get all docks
        public async Task<List<DockDto>> GetAllAsync()
        {
            var docks = await _dockRepository.GetAllAsync();
            return docks.Select(ToDto).ToList();
        }

        // Get dock by ID
        public async Task<DockDto> GetByIdAsync(DockId id)
        {
            var dock = await _dockRepository.GetByIdAsync(id);
            if (dock == null)
                return null;

            return ToDto(dock);
        }

        // Add a new dock
        public async Task<DockDto> AddAsync(CreateDockDto dto)
        {
            var dock = new Dock(dto.DockName, dto.DockLocation, dto.Depth, dto.Length, dto.MaxDraft);

            var vesselTypes = await ValidateAndGetVesselTypesAsync(dto.AllowedVesselTypes ?? new List<Guid>());
            foreach (var vt in vesselTypes)
            {
                dock.AllowVesselType(vt);
            }

            await _dockRepository.AddAsync(dock);
            await _unitOfWork.CommitAsync();

            return ToDto(dock);
        }

        // Update an existing dock
        public async Task<DockDto> UpdateAsync(UpdateDockDto dto, Guid id)
        {
            var dock = await _dockRepository.GetByIdAsync(new DockId(id));
            if (dock == null)
                return null;

            dock.UpdateDock(dto.DockName, dto.DockLocation, dto.Depth, dto.Length, dto.MaxDraft);

            if (dto.AllowedVesselTypes != null)
            {
                var vesselTypes = await ValidateAndGetVesselTypesAsync(dto.AllowedVesselTypes);
                dock.AllowedVesselTypes.Clear();
                foreach (var vt in vesselTypes)
                {
                    dock.AllowVesselType(vt);
                }
            }

            await _unitOfWork.CommitAsync();
            return ToDto(dock);
        }

        // Delete a dock
        public async Task<DockDto> DeleteAsync(DockId id)
        {
            var dock = await _dockRepository.GetByIdAsync(id);
            if (dock == null)
                return null;

            _dockRepository.Remove(dock);
            await _unitOfWork.CommitAsync();

            return ToDto(dock);
        }

        // Helper method: validate vessel type IDs and get entities
        private async Task<List<VesselType>> ValidateAndGetVesselTypesAsync(List<Guid> vesselTypeIds)
        {
            if (vesselTypeIds == null || !vesselTypeIds.Any())
                return new List<VesselType>();

            var vesselTypes = await _vesselTypeRepository.GetByIdsAsync(vesselTypeIds);
            var foundIds = vesselTypes.Select(vt => vt.Id.AsGuid()).ToHashSet();

            var missing = vesselTypeIds.Where(id => !foundIds.Contains(id)).ToList();
            if (missing.Any())
                throw new BusinessRuleValidationException($"Invalid vessel type IDs: {string.Join(", ", missing)}");

            return vesselTypes;
        }

        // Mapper from Dock domain entity to DockDto
        private DockDto ToDto(Dock dock)
        {
            return new DockDto
            {
                Id = dock.Id.AsGuid(),
                DockName = dock.DockName,
                DockLocation = dock.DockLocation,
                Depth = dock.Depth,
                Length = dock.Length,
                MaxDraft = dock.MaxDraft,
                AllowedVesselTypes = dock.AllowedVesselTypes.Select(vt => new VesselTypeDto
                {
                    TypeId = vt.Id.AsGuid(),
                    TypeName = vt.TypeName
                }).ToList()
            };
        }
        public async Task<List<DockDto>> GetByNameAsync(string name)
{
    var docks = await _dockRepository.GetByNameAsync(name);
    return docks.Select(ToDto).ToList();
}

public async Task<List<DockDto>> GetByLocationAsync(string location)
{
    var docks = await _dockRepository.GetByLocationAsync(location);
    return docks.Select(ToDto).ToList();
}

public async Task<List<DockDto>> GetByVesselTypeAsync(Guid vesselTypeId)
{
    var docks = await _dockRepository.GetByVesselTypeAsync(vesselTypeId);
    return docks.Select(ToDto).ToList();
}
public async Task<List<DockDto>> SearchAsync(string? name, string? location, Guid? vesselTypeId)
{
    var docks = await _dockRepository.SearchAsync(name, location, vesselTypeId);
    return docks.Select(ToDto).ToList();
}


    }
}
