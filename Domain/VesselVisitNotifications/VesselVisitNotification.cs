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

        // --- PROPIEDADES AÑADIDAS PARA US 2.2.7 ---

        // Almacena el muelle asignado
        public DockId? AssignedDockId { get; private set; }

        // Almacena la razón del rechazo
        public string? RejectionReason { get; private set; }

        // Propiedades de auditoría (AC4)
        public Guid? DecidingOfficerId { get; private set; } // Asumimos Guid, podría ser un Value Object "UserId"
        public DateTime? DecisionTimestamp { get; private set; }

        // --- FIN PROPIEDADES AÑADIDAS ---

        private VesselVisitNotification() { } // Constructor para EF Core

        public VesselVisitNotification(VesselVisitNotificationId id /*, ... */)
        {
            this.Id = id;
            this.Status = NotificationStatus.InProgress;
            this.CargoManifest = new CargoManifest("");
        }

        // --- LÓGICA DE US 2.2.9 (EXISTENTE) ---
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