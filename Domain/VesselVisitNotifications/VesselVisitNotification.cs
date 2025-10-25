using System;
using DDDSample.Domain.Shared;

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

        /**
         * Envía la notificación para aprobación.
         * REGLA: Solo se puede enviar si está 'InProgress'.
         */
        public void SubmitForApproval()
        {
            if (this.Status != NotificationStatus.InProgress)
            {
                throw new InvalidOperationException("Notification can only be submitted if it is 'In Progress'.");
            }

            // (Opcional) Validación: No se puede enviar sin datos de manifiesto
            if (string.IsNullOrWhiteSpace(this.CargoManifest.Data))
            {
                throw new InvalidOperationException("Cannot submit: Cargo manifest data is required.");
            }

            this.Status = NotificationStatus.Submitted;
        }
    }
}