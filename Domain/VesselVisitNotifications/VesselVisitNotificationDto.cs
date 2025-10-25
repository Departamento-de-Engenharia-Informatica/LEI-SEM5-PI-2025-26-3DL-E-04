namespace DDDSample.Domain.VesselVisitNotifications
{
    public class VesselVisitNotificationDto
    {
        public Guid Id { get; set; }
        public string Status { get; set; }
        public string CargoManifestData { get; set; }
        // ... (otras propiedades)

        // --- CAMPOS AÑADIDOS PARA US 2.2.7 ---
        public Guid? AssignedDockId { get; set; }
        public string? RejectionReason { get; set; }
        public Guid? DecidingOfficerId { get; set; }
        public DateTime? DecisionTimestamp { get; set; }
    }
}

// THE CODE ABOVE MUST GO IN THE SAME FILE AS 2.2.9 AND MAYBE ANOTHER MORE
