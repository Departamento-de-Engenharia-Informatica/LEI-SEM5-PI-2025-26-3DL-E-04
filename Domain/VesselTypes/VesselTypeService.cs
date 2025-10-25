using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.VesselTypes
{
    public class VesselTypeService 
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IVesselTypeRepository _vesselTypeRepository;

        public VesselTypeService(IUnitOfWork unitOfWork, IVesselTypeRepository vesselTypeRepository)
        {
            _unitOfWork = unitOfWork;
            _vesselTypeRepository = vesselTypeRepository;
        }

        public async Task<List<VesselTypeDto>> GetAllAsync()
        {
            var vesselTypes = await _vesselTypeRepository.GetAllAsync();
            return vesselTypes.Select(ToDto).ToList();
        }

        private VesselTypeDto ToDto(VesselType vesselType)
        {
            return new VesselTypeDto(
                vesselType.Id.AsGuid(),
                vesselType.Name,
                vesselType.Description,
                vesselType.Capacity,
                vesselType.Constraints
            );
        }

        public async Task<VesselTypeDto> GetByIdAsync(Guid id)
        {
            var vesselType = await _vesselTypeRepository.GetByIdAsync(new VesselTypeId(id));
            if (vesselType == null)
                return null;

            return ToDto(vesselType);
        }

        public async Task<VesselTypeDto> AddAsync(CreatingVesselTypeDto dto)
        {
            var vesselType = new VesselType(
                dto.Name,
                dto.Description,
                dto.Capacity,
                dto.Constraints
            );

            await _vesselTypeRepository.AddAsync(vesselType);
            await _unitOfWork.CommitAsync();

            return ToDto(vesselType);
        }

        public async Task<VesselTypeDto> UpdateAsync(UpdatingVesselTypeDto dto)
        {
            var vesselType = await _vesselTypeRepository.GetByIdAsync(new VesselTypeId(dto.Id));
            if (vesselType == null)
                return null;
            
            vesselType.ChangeName(dto.Name);
            vesselType.ChangeDescription(dto.Description);
            vesselType.ChangeCapacity(dto.Capacity);
            vesselType.ChangeConstraints(dto.Constraints);

            await _unitOfWork.CommitAsync();

            return ToDto(vesselType);
        }

        public async Task<VesselTypeDto> DeleteAsync(Guid id)
        {
            var vesselType = await _vesselTypeRepository.GetByIdAsync(new VesselTypeId(id));
            if (vesselType == null)
                return null;

            _vesselTypeRepository.Remove(vesselType);
            await _unitOfWork.CommitAsync();

            return ToDto(vesselType);
        }
    }
}