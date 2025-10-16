// En la carpeta /Repositories/StaffMemberRepository.cs
using PortManagement.Models;
using Microsoft.EntityFrameworkCore; // Asegúrate de tener el using para el contexto
using System;
using System.Threading.Tasks;

namespace PortManagement.Repositories
{
    // Opcional pero recomendado: crear una interfaz para el repositorio
    public interface IStaffMemberRepository
    {
        Task AddAsync(StaffMember staffMember);
        Task<StaffMember?> GetByIdAsync(Guid id);
        Task<StaffMember?> GetByMecanographicNumberAsync(string number);
        void Update(StaffMember staffMember);
    }

    public class StaffMemberRepository : IStaffMemberRepository
    {
        private readonly PortManagementContext _context;

        public StaffMemberRepository(PortManagementContext context)
        {
            _context = context;
        }

        public async Task AddAsync(StaffMember staffMember)
        {
            await _context.StaffMembers.AddAsync(staffMember);
        }

        public async Task<StaffMember?> GetByIdAsync(Guid id)
        {
            // Include Qualifications para cargar los datos relacionados
            return await _context.StaffMembers
                .Include(s => s.Qualifications)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<StaffMember?> GetByMecanographicNumberAsync(string number)
        {
            return await _context.StaffMembers
                .FirstOrDefaultAsync(s => s.MecanographicNumber == number);
        }

        public void Update(StaffMember staffMember)
        {
            _context.StaffMembers.Update(staffMember);
        }
    }
}