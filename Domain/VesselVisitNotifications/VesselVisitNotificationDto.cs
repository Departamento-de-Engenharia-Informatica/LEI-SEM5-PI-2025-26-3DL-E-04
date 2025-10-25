namespace DDDSample.Domain.VesselVisitNotifications
{
    public class VesselVisitNotificationDto
    {
        public Guid Id { get; set; }
        public string Status { get; set; }
        public string CargoManifestData { get; set; }
        // ... (otras propiedades que quieras devolver)
    }
}