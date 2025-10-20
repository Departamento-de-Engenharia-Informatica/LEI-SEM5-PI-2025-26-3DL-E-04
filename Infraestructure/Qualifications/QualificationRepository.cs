using Microsoft.EntityFrameworkCore;
using DDDSample.Domain.Qualifications;
using DDDSample.Infrastructure.Shared;

namespace DDDSample.Infrastructure.Qualifications
{
    public class QualificationRepository : BaseRepository<Qualification, QualificationId>, IQualificationRepository
    {
        public QualificationRepository(PortManagementContext context) : base(context.Qualifications)
        {
        }

        public async Task<List<Qualification>> GetByIdsAsync(IEnumerable<QualificationId> ids)
        {
            var idValues = ids.Select(id => id.Value);
            return await _dbSet
                .Where(q => idValues.Contains(q.Id.Value))
                .ToListAsync();
        }
    }
}