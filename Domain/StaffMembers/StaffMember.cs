using DDDSample.Domain.Qualifications;
using DDDSample.Domain.Shared;

namespace DDDSample.Domain.StaffMembers
{
    public class StaffMember : Entity<StaffMemberId>, IAggregateRoot
    {
        public MecanographicNumber MecanographicNumber { get; private set; }
        public string ShortName { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public string OperationalWindow { get; private set; }
        public StaffStatus Status { get; private set; }

        // Relación Muchos-a-Muchos
        public ICollection<Qualification> Qualifications { get; private set; } = new List<Qualification>();

        private StaffMember() {} // Para EF Core

        public StaffMember(StaffMemberId id, MecanographicNumber mecNumber, string shortName, string email, string phone, string operationalWindow)
        {
            this.Id = id;
            this.MecanographicNumber = mecNumber;
            this.ShortName = shortName;
            this.Email = email;
            this.Phone = phone;
            this.OperationalWindow = operationalWindow;
            this.Status = StaffStatus.Active; // Estado inicial por defecto
        }

        // --- LÓGICA DE NEGOCIO (Métodos) ---

        public void UpdateDetails(string newShortName, string newEmail, string newPhone, string newOpWindow)
        {
            if (!string.IsNullOrWhiteSpace(newShortName))
                this.ShortName = newShortName;
            
            if (!string.IsNullOrWhiteSpace(newEmail))
                this.Email = newEmail;
            
            if (!string.IsNullOrWhiteSpace(newPhone))
                this.Phone = newPhone;

            if (newOpWindow != null) // Permitir borrar la ventana
                this.OperationalWindow = newOpWindow;
        }

        public void SetQualifications(List<Qualification> qualifications)
        {
            this.Qualifications = qualifications ?? new List<Qualification>();
        }

        public void Deactivate()
        {
            if (this.Status == StaffStatus.Inactive)
            {
                throw new InvalidOperationException("Staff member is already inactive.");
            }
            this.Status = StaffStatus.Inactive;
        }

        public void Reactivate()
        {
            if (this.Status == StaffStatus.Active)
            {
                throw new InvalidOperationException("Staff member is already active.");
            }
            this.Status = StaffStatus.Active;
        }
    }
}