using System;
using DDDSample.Domain.Shared;
using DDDSample.Domain.Docks; // Importante: Necesitamos la referencia al dominio de Docks

namespace DDDSample.Domain.VesselVisitNotifications
{
    public class VesselVisitNotification : Entity<VesselVisitNotificationId>, IAggregateRoot
    {
        public NotificationStatus Status { get; private set; }
        public CargoManifest CargoManifest { get; private set; }
        // ... (Otras propiedades: IMO, ETA, ETD, etc.)

        private VesselVisitNotification() {} // Constructor para EF Core

        // Asumo que tienes un constructor para crearla (de US 2.2.8)
        public VesselVisitNotification(VesselVisitNotificationId id /*, ... otros datos */)
        {
            this.Id = id;
            this.Status = NotificationStatus.InProgress;
            this.CargoManifest = new CargoManifest(""); // Inicial
        }

        // --- LÓGICA CLAVE PARA US 2.2.9 ---

        /**
         * Actualiza los datos de la notificación.
         * REGLA: Solo se puede modificar si está 'InProgress'.
         */
        public void UpdateData(CargoManifest newCargoManifest)
        {
            if (this.Status != NotificationStatus.InProgress)
            {
                throw new InvalidOperationException("Notification can only be modified while 'In Progress'.");
            }
            this.CargoManifest = newCargoManifest;
        }

        public void SubmitForApproval()
        {
            if (this.Status != NotificationStatus.InProgress)
            {
                throw new InvalidOperationException("Notification can only be submitted if it is 'In Progress'.");
            }
            this.Status = NotificationStatus.Submitted;
        }

        // --- LÓGICA DE NEGOCIO AÑADIDA PARA US 2.2.7 ---

        /**
         * Aprueba la notificación.
         * REGLA: Solo se puede aprobar si está 'Submitted'.
         */
        public void Approve(DockId dockId, Guid officerId)
        {
            if (this.Status != NotificationStatus.Submitted)
            {
                throw new InvalidOperationException("Only 'Submitted' notifications can be approved.");
            }

            this.Status = NotificationStatus.Approved;
            this.AssignedDockId = dockId;
            this.RejectionReason = null; // Limpiar por si se había rechazado antes
            this.DecidingOfficerId = officerId;
            this.DecisionTimestamp = DateTime.UtcNow;
        }

        /**
         * Rechaza la notificación.
         * REGLA: Solo se puede rechazar si está 'Submitted'.
         */
        public void Reject(string reason, Guid officerId)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException("A valid reason is required for rejection.");
            }

            if (this.Status != NotificationStatus.Submitted)
            {
                throw new InvalidOperationException("Only 'Submitted' notifications can be rejected.");
            }

            this.Status = NotificationStatus.Rejected;
            this.RejectionReason = reason;
            this.AssignedDockId = null; // Limpiar por si se había aprobado antes
            this.DecidingOfficerId = officerId;
            this.DecisionTimestamp = DateTime.UtcNow;
        }
    }
}

// THE CODE ABOVE MUST GO IN THE SAME FILE AS 2.2.9 AND MAYBE ANOTHER MORE

            // (Opcional) Validación: No se puede enviar sin datos de manifiesto
            if (string.IsNullOrWhiteSpace(this.CargoManifest.Data))
            {
                throw new InvalidOperationException("Cannot submit: Cargo manifest data is required.");
            }

            this.Status = NotificationStatus.Submitted;
        }
    }
}
