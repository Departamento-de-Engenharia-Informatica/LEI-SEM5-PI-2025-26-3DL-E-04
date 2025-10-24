using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DDDSample1.Domain.Shared;
using DDDSample1.Domain.VesselTypes;

namespace DDDSample1.Domain.Docks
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
        public async Task<DockDto> AddDockAsync(CreatingDockDto dto)
        {
            var dock = new Dock(
                new DockName(dto.DockName),
                new DockLocation(dto.DockLocation),
                new Depth(dto.Depth),
                new Length(dto.Length),
                new MaxDraft(dto.MaxDraft)
            );
            var vesselTypes = await ValidateAndGetVesselTypesAsync(dto.AllowedVesselTypes ?? new List<Guid>());
            foreach (var vt in vesselTypes)
            {
                dock.AllowVesselType(vt);
            }

            await _dockRepository.AddDockAsync(dock);
            await _unitOfWork.CommitAsync();

            return ToDto(dock);
        }

        // Update an existing dock
        public async Task<DockDto> UpdateDockAsync(UpdatingDockDto dto, Guid id)
        {
            var dock = await _dockRepository.GetByIdAsync(new DockId(id));
            if (dock == null)
                return null;

            dock.UpdateDock(
                dto.DockName != null ? new DockName(dto.DockName) : null,
                dto.DockLocation != null ? new DockLocation(dto.DockLocation) : null,
                dto.Depth.HasValue ? new Depth(dto.Depth.Value) : null,
                dto.Length.HasValue ? new Length(dto.Length.Value) : null,
                dto.MaxDraft.HasValue ? new MaxDraft(dto.MaxDraft.Value) : null
            );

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
        // public async Task<DockDto> DeleteAsync(DockId id)
        // {
        //     var dock = await _dockRepository.GetByIdAsync(id);
        //     if (dock == null)
        //         return null;

        //     _dockRepository.Remove(dock);
        //     await _unitOfWork.CommitAsync();

        //     return ToDto(dock);
        // }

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
                DockName = dock.DockName.Value,
                DockLocation = dock.DockLocation.Value,
                Depth = dock.Depth.Value,
                Length = dock.Length.Value,
                MaxDraft = dock.MaxDraft.Value,
                AllowedVesselTypes = dock.AllowedVesselTypes.Select(vt => new VesselTypeDto
                {
                    TypeId = vt.Id.AsGuid(),
                    TypeName = vt.TypeName.Value // Assuming VesselTypeName is also a value object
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
