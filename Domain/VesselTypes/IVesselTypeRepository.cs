using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.VesselTypes
{
    public interface IVesselTypeRepository : IRepository<VesselType, VesselTypeId>
    {
        Task<List<VesselType>> GetByNameAsync(string name);
        Task<List<VesselType>> GetByDescriptionAsync(string description);
        Task<List<VesselType>> GetByCapacityRangeAsync(int minCapacity, int maxCapacity);
        Task<List<VesselType>> GetByConstraintsAsync(int maxRows, int maxBays, int maxTiers);
        Task<List<VesselType>> SearchAsync(string? name, string? description, int? minCapacity, int? maxCapacity);
    }
}
