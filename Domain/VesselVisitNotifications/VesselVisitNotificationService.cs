using System;
using System.Threading.Tasks;
using DDDSample.Domain.Shared;
using DDDSample.Domain.Docks; // Importante: Inyectar la interfaz del repositorio de Docks

namespace DDDSample.Domain.VesselVisitNotifications
{
    public class VesselVisitNotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IVesselVisitNotificationRepository _notificationRepo;
        private readonly IDockRepository _dockRepo; // <-- AÑADIR ESTA DEPENDENCIA

        public VesselVisitNotificationService(
            IUnitOfWork unitOfWork,
            IVesselVisitNotificationRepository notificationRepo,
            IDockRepository dockRepo) // <-- AÑADIR AL CONSTRUCTOR
        {
            _unitOfWork = unitOfWork;
            _notificationRepo = notificationRepo;
            _dockRepo = dockRepo; // <-- AÑADIR ASIGNACIÓN
        }

        // --- MÉTODO EXISTENTE DE US 2.2.9 ---
        public async Task<VesselVisitNotificationDto> UpdateAsync(VesselVisitNotificationId id, UpdateVesselVisitNotificationDto dto)
        {
            var notification = await _notificationRepo.GetByIdAsync(id);
            if (notification == null)
            {
                throw new EntityNotFoundException("Vessel Visit Notification not found.");
            }

            if (dto.CargoManifestData != null)
            {
                notification.UpdateData(new CargoManifest(dto.CargoManifestData));
            }

            if (dto.Submit == true)
            {
                notification.SubmitForApproval();
            }

            await _unitOfWork.CompleteAsync();
            return MapToDto(notification);
        }

        // --- MÉTODOS NUEVOS AÑADIDOS PARA US 2.2.7 ---

        public async Task<VesselVisitNotificationDto> ApproveAsync(VesselVisitNotificationId notificationId, ApproveNotificationDto dto, Guid officerId)
        {
            // 1. Obtener la notificación
            var notification = await _notificationRepo.GetByIdAsync(notificationId);
            if (notification == null)
                throw new EntityNotFoundException("Vessel Visit Notification not found.");

            // 2. Validar el Agregado 'Dock' (AC1)
            var dockId = new DockId(dto.DockId);
            var dock = await _dockRepo.GetByIdAsync(dockId);
            if (dock == null)
                throw new ArgumentException("Invalid Dock ID. The specified dock does not exist.");

            // 3. Llamar a la lógica de negocio en la Entidad
            notification.Approve(dockId, officerId);

            // 4. Guardar cambios
            await _unitOfWork.CompleteAsync();

            return MapToDto(notification);
        }

        public async Task<VesselVisitNotificationDto> RejectAsync(VesselVisitNotificationId notificationId, RejectNotificationDto dto, Guid officerId)
        {
            // 1. Obtener la notificación
            var notification = await _notificationRepo.GetByIdAsync(notificationId);
            if (notification == null)
                throw new EntityNotFoundException("Vessel Visit Notification not found.");

            // 2. Llamar a la lógica de negocio en la Entidad (AC2)
            notification.Reject(dto.Reason, officerId);

            // 3. Guardar cambios
            await _unitOfWork.CompleteAsync();

            return MapToDto(notification);
        }

        // --- MÉTODO DE MAPEO (ACTUALIZADO) ---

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
                CargoManifestData = n.CargoManifest.Data,

                // --- Campos añadidos ---
                AssignedDockId = n.AssignedDockId?.Value, // Convertir DockId a Guid?
                RejectionReason = n.RejectionReason,
                DecidingOfficerId = n.DecidingOfficerId,
                DecisionTimestamp = n.DecisionTimestamp
            };
        }
    }
}

// THE CODE ABOVE MUST GO IN THE SAME FILE AS 2.2.9 AND MAYBE ANOTHER MORE
                CargoManifestData = n.CargoManifest.Data
            };
        }
    }
}
