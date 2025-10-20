using System.ComponentModel.DataAnnotations;

namespace DDDSample.Domain.VesselVisitNotifications
{
    public class UpdateVesselVisitNotificationDto
    {
        // El agente puede actualizar el manifiesto
        public string? CargoManifestData { get; set; }

        // El agente puede cambiar el estado a "Submitted"
        public bool? Submit { get; set; }
    }
}