using DDDSample.Domain.Shared;

namespace DDDSample.Domain.Qualifications
{
    public interface IQualificationRepository : IRepository<Qualification, QualificationId>
    {
        Task<List<Qualification>> GetByIdsAsync(IEnumerable<QualificationId> ids);
    }
}