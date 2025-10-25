using DDDSample.Domain.Shared;

namespace DDDSample.Domain.StaffMembers
{
    public interface IStaffMemberRepository : IRepository<StaffMember, StaffMemberId>
    {
        Task<StaffMember?> GetByMecanographicNumberAsync(MecanographicNumber mecNumber);
        
        // Sobreescribimos GetByIdAsync para asegurarnos de que cargue las cualificaciones
        new Task<StaffMember?> GetByIdAsync(StaffMemberId id);
    }
}