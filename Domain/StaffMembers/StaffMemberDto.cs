// (IMPORTANT: This DTO also needs to be in QualificationDto)
using DDDSample.Domain.Qualifications;

namespace DDDSample.Domain.StaffMembers
{
    public class StaffMemberDto
    {
        public Guid Id { get; set; }
        public string MecanographicNumber { get; set; }
        public string ShortName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string OperationalWindow { get; set; }
        public string Status { get; set; }
        public List<QualificationDto> Qualifications { get; set; } = new();
    }
}