using Microsoft.EntityFrameworkCore;
using DDDSample.Domain.StaffMembers;
using DDDSample.Infrastructure.Shared;

namespace DDDSample.Infrastructure.StaffMembers
{
    public class StaffMemberRepository : BaseRepository<StaffMember, StaffMemberId>, IStaffMemberRepository
    {
        public StaffMemberRepository(PortManagementContext context) : base(context.StaffMembers)
        {
        }

        // Cargamos las cualificaciones
        public override async Task<StaffMember?> GetByIdAsync(StaffMemberId id)
        {
            return await _dbSet
                .Include(s => s.Qualifications)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<StaffMember?> GetByMecanographicNumberAsync(MecanographicNumber mecNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(s => s.MecanographicNumber == mecNumber);
        }
    }
}