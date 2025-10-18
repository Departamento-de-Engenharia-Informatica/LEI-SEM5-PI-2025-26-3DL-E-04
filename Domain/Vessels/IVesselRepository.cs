using PortManagement.Domain.Shared;

namespace PortManagement.Domain.Vessels
{
    public interface IVesselRepository : IRepository<Vessel, VesselId>
    {
        Task<Vessel> GetByIMOAsync(string imo);
        Task<List<Vessel>> GetByTypeAsync(Guid vesselTypeId);
    }
}
