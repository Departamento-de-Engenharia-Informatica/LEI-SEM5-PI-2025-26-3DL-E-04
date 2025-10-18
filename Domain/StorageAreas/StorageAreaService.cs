using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PortManagement.Domain.Shared;
using PortManagement.Domain.Docks;

namespace PortManagement.Domain.StorageAreas
{
    public class StorageAreaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStorageAreaRepository _storageAreaRepository;
        private readonly IDockRepository _dockRepository;

        public StorageAreaService(
            IUnitOfWork unitOfWork,
            IStorageAreaRepository storageAreaRepository,
            IDockRepository dockRepository)
        {
            _unitOfWork = unitOfWork;
            _storageAreaRepository = storageAreaRepository;
            _dockRepository = dockRepository;
        }

        // ---------------------------
        // Getters
        // ---------------------------

        public async Task<List<StorageAreaDto>> GetAllAsync()
        {
            var storageAreas = await _storageAreaRepository.GetAllAsync();
            var docks = await _dockRepository.GetAllAsync();

            return storageAreas.Select(area => ToDto(area, docks)).ToList();
        }

        public async Task<StorageAreaDto> GetByIdAsync(StorageAreaId id)
        {
            var storageArea = await _storageAreaRepository.GetByIdAsync(id);
            if (storageArea == null)
                return null;

            var docks = await _dockRepository.GetAllAsync();
            return ToDto(storageArea, docks);
        }

        // ---------------------------
        // Create
        // ---------------------------

        public async Task<StorageAreaDto> AddAsync(CreateStorageAreaDto dto)
        {
            if (dto.CurrentOccupancy > dto.MaxCapacity)
                throw new BusinessRuleValidationException("Current occupancy cannot exceed maximum capacity.");

            var storageArea = new StorageArea(
                dto.StorageAreaType,
                dto.StorageAreaLocation,
                dto.MaxCapacity,
                dto.CurrentOccupancy
            );

            await ValidateAndAssignDockDistancesAsync(storageArea, dto.DockDistances, dto.StorageAreaType);

            await _storageAreaRepository.AddAsync(storageArea);
            await _unitOfWork.CommitAsync();

            var docks = await _dockRepository.GetAllAsync();
            return ToDto(storageArea, docks);
        }

        // ---------------------------
        // Update
        // ---------------------------

        public async Task<StorageAreaDto> UpdateAsync(UpdateStorageAreaDto dto, Guid id)
        {
            var storageArea = await _storageAreaRepository.GetByIdAsync(new StorageAreaId(id));
            if (storageArea == null)
                return null;

            if (dto.CurrentOccupancy > dto.MaxCapacity)
                throw new BusinessRuleValidationException("Current occupancy cannot exceed maximum capacity.");

            storageArea.UpdateStorageArea(dto.MaxCapacity, dto.CurrentOccupancy);

            await ValidateAndAssignDockDistancesAsync(storageArea, dto.DockDistances, dto.StorageAreaType);

            await _unitOfWork.CommitAsync();

            var docks = await _dockRepository.GetAllAsync();
            return ToDto(storageArea, docks);
        }

        // ---------------------------
        // Delete
        // ---------------------------

        public async Task<StorageAreaDto> DeleteAsync(StorageAreaId id)
        {
            var storageArea = await _storageAreaRepository.GetByIdAsync(id);
            if (storageArea == null)
                return null;

            _storageAreaRepository.Remove(storageArea);
            await _unitOfWork.CommitAsync();

            var docks = await _dockRepository.GetAllAsync();
            return ToDto(storageArea, docks);
        }

        // ---------------------------
        // Helper methods
        // ---------------------------

        private async Task ValidateAndAssignDockDistancesAsync(StorageArea storageArea, Dictionary<Guid, double> dockDistances, string storageAreaType)
        {
            var allDocks = await _dockRepository.GetAllAsync();

            if (storageAreaType.Equals("Warehouse", StringComparison.OrdinalIgnoreCase))
            {
                // Warehouse must have distances to all docks
                foreach (var dock in allDocks)
                {
                    if (!dockDistances.ContainsKey(dock.Id))
                        throw new BusinessRuleValidationException($"Distance to dock '{dock.Name}' must be specified for warehouses.");
                }

                storageArea.SetDockDistances(dockDistances);
            }
            else if (storageAreaType.Equals("Yard", StringComparison.OrdinalIgnoreCase))
            {
                // Yards must have at least one valid dock
                if (dockDistances == null || dockDistances.Count == 0)
                    throw new BusinessRuleValidationException("A yard must serve at least one dock.");

                foreach (var dockId in dockDistances.Keys)
                {
                    if (!allDocks.Any(d => d.Id == dockId))
                        throw new BusinessRuleValidationException($"Dock with ID '{dockId}' does not exist.");
                }

                storageArea.SetDockDistances(dockDistances);
            }
            else
            {
                throw new BusinessRuleValidationException($"Invalid storage area type: {storageAreaType}");
            }
        }

        private StorageAreaDto ToDto(StorageArea storageArea, IEnumerable<Dock> allDocks)
        {
            // Convert dictionary to a list of dock-distance pairs with names
            var dockInfo = storageArea.DockDistances.Select(pair =>
            {
                var dock = allDocks.FirstOrDefault(d => d.Id == pair.Key);
                return new DockDistanceDto
                {
                    DockId = pair.Key,
                    DockName = dock?.Name ?? "Unknown Dock",
                    Distance = pair.Value
                };
            }).ToList();

            return new StorageAreaDto
            {
                Id = storageArea.Id.AsGuid(),
                StorageAreaType = storageArea.Type,
                StorageAreaLocation = storageArea.Location,
                MaxCapacity = storageArea.MaxCapacity,
                CurrentOccupancy = storageArea.CurrentOccupancy,
                DockDistances = dockInfo
            };
        }
    }
}
