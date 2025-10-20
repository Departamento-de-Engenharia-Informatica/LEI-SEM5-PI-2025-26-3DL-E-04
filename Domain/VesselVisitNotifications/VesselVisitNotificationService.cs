using System;
using System.Threading.Tasks;
using DDDSample.Domain.Shared;

namespace DDDSample.Domain.VesselVisitNotifications
{
    public class VesselVisitNotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IVesselVisitNotificationRepository _repository;

        public VesselVisitNotificationService(IUnitOfWork unitOfWork, IVesselVisitNotificationRepository repository)
        {
            _unitOfWork = unitOfWork;
            _repository = repository;
        }

        public async Task<VesselVisitNotificationDto> UpdateAsync(VesselVisitNotificationId id, UpdateVesselVisitNotificationDto dto)
        {
            // 1. Obtener la entidad de la base de datos
            var notification = await _repository.GetByIdAsync(id);
            if (notification == null)
            {
                // (Debes crear esta excepción personalizada en la carpeta Domain/Shared o Exceptions)
                throw new EntityNotFoundException("Vessel Visit Notification not found."); 
            }

            // 2. Ejecutar la lógica de negocio (que está en la Entidad)
            if (dto.CargoManifestData != null)
            {
                var newManifest = new CargoManifest(dto.CargoManifestData);
                notification.UpdateData(newManifest);
            }

            // 3. Ejecutar la transición de estado (también en la Entidad)
            if (dto.Submit == true)
            {
                notification.SubmitForApproval();
            }

            // 4. Guardar los cambios en la base de datos
            await _unitOfWork.CompleteAsync();

            // 5. Devolver el DTO de respuesta
            return MapToDto(notification);
        }

        private VesselVisitNotificationDto MapToDto(VesselVisitNotification n)
        {
            return new VesselVisitNotificationDto
            {
                Id = n.Id.Value,
                Status = n.Status.ToString(),
                CargoManifestData = n.CargoManifest.Data
            };
        }
    }
}