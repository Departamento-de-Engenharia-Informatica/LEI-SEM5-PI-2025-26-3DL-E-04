using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Task;
using DDDSample1.Domain.Shared;
using PortManagementSystem.Domain.Vessels;
using PortManagement.Domain.VesselTypes;
using PortManagement.Domain.ShippingAgentOrganization;

namespace PortManagement.Domain.Vessels
{
    public class VesselService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IvesselRepository _vesselRepository;

        public VesselService(IUnitOfWork unitOfWork, IvesselRepository vesselRepository)
        {
            _unitOfWork = unitOfWork;
            _vesselRepository = vesselRepository;
        }

        private VesselDto ToDto(Vessel vessel)
        {
            return new VesselDto
            {
                Id = vessel.Id.AsGuid(),
                IMO = vessel.IMO.AsInt(),
                vesselName = vessel.VesselName.Value,
                vesselType = new VesselTypeDto
                {
                    Id = vessel.VesselType.Id.AsGuid(),
                    Name = vessel.VesselType.Name,
                    Description = vessel.VesselType.Description,
                    Capacity = vessel.VesselType.Capacity,
                    MaxRows = vessel.VesselType.Constraints.MaxRows,
                    MaxBays = vessel.VesselType.Constraints.MaxBays,
                    MaxTiers = vessel.VesselType.Constraints.MaxTiers,
                },
                Owner = new ShippingAgentOrganizationDto
                {
                    Id = vessel.Owner.Id.AsGuid(),
                    Name = vessel.Owner.Name
                }
            };
        }

        public async Task<List<VesselDto>> GetAllAsync()
        {
            var vessels = await _vesselRepository.GetAllAsync();
            return vessels.Select(ToDto).ToList();
        }

        public async Task<VesselDto> GetByIdAsync(Guid id)
        {
            var vessel = await _vesselRepository.GetByIdAsync(new VesselId(id));
            if (vessel == null)
                return null;
            
            return ToDto(vessel);
        }

        public async Task<VesselDto> GetByIMOAsync(string imo)
        {
            var vessel = await _vesselRepository.GetByIMOAsync(imo);
            if (vessel == null)
                return null;
            
            return ToDto(vessel);
        }

        public async Task<VesselDto> AddAsync(CreateVesselDto dto)
        {
            var vessel = new Vessel(
                new IMO(dto.IMO),
                new VesselName(dto.VesselName),
                null, // VesselType - to be added later
                null // Owner - to be added later
            );

            await _vesselRepository.AddAsync(vessel);
            await _unitOfWork.CommitAsync();

            return ToDto(vessel);
        }

        public async Task<VesselDto> UpdateAsync(Guid id, UpdateVesselDto dto)
        {
            var vessel = await _vesselRepository.GetByIdAsync(new VesselId(id));
            if (vessel == null)
                return null;

            if (!string.IsNullOrEmpty(dto.VesselName))
                vessel.UpdateVessel(new VesselName(dto.VesselName), null);
        
        await _unitOfWork.CommitAsync();

        return ToDto(vessel);
        }

        public async Task<VesselDto> DeleteAsync(Guid id)
        {
            var vessel = await _vesselRepository.GetByIdAsync(new VesselId(id));
            if (vessel == null)
                return null;
            
            _vesselRepository.Remove(vessel);
            await _unitOfWork.CommitAsync();

            return ToDto(vessel);
        }
    }
}