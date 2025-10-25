using DDDSample1.Domain.Shared;

namespace PortManagement.Domain.Vessels
{
    public interface IVesselRepository : IRepository<Vessel, VesselId>
    {
        Task<Vessel> GetByIMOAsync(string imo);
        Task<List<Vessel>> GetByTypeAsync(Guid vesselTypeId);

        // Add these methods for name and operator searches:
        Task<List<Vessel>> GetByNameAsync(string name);
        Task<List<Vessel>> GetByOperatorAsync(string operatorName);

        // Or, for flexibility, a single search method with optional parameters:
        Task<List<Vessel>> SearchAsync(string? imo, string? name, string? operatorName);
    }
}
