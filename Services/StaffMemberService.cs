// En /Services/StaffMemberService.cs
using PortManagement.Models;
using Microsoft.EntityFrameworkCore; // Importante añadir este using
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Collections.Generic;

namespace PortManagement.Services
{
    public class StaffMemberService
    {
        // CORRECCIÓN: Inyectamos el DbContext directamente.
        private readonly PortManagementContext _context;

        public StaffMemberService(PortManagementContext context)
        {
            _context = context;
        }

        public async Task<StaffMemberDto> CreateStaffMemberAsync(CreateStaffMemberDto dto)
        {
            // 1. Validar que el número mecanográfico no exista
            var existingMember = await _context.StaffMembers
                .FirstOrDefaultAsync(s => s.MecanographicNumber == dto.MecanographicNumber);
            if (existingMember != null)
            {
                throw new InvalidOperationException("A staff member with this mecanographic number already exists.");
            }

            // 2. Validar y obtener las cualificaciones desde la base de datos
            List<Qualification> qualifications = new List<Qualification>();
            if (dto.QualificationIds != null && dto.QualificationIds.Any())
            {
                qualifications = await _context.Qualifications
                    .Where(q => dto.QualificationIds.Contains(q.Id))
                    .ToListAsync();
                
                if (qualifications.Count != dto.QualificationIds.Count)
                {
                    throw new ArgumentException("One or more qualification IDs are invalid.");
                }
            }

            // 3. Crear la entidad de dominio
            var staffMember = new StaffMember(dto);
            staffMember.SetQualifications(qualifications);
            
            // 4. Añadir al contexto y guardar cambios
            _context.StaffMembers.Add(staffMember);
            await _context.SaveChangesAsync(); // Esto es el equivalente a "UnitOfWork.CompleteAsync()"

            // 5. Mapear a DTO para devolverlo
            return MapToDto(staffMember);
        }

        public async Task<StaffMemberDto?> DeactivateStaffMemberAsync(Guid id)
        {
            var staffMember = await _context.StaffMembers.FindAsync(id);
            if (staffMember == null) return null;

            staffMember.Deactivate();

            await _context.SaveChangesAsync();

            return MapToDto(staffMember);
        }

        // Puedes añadir aquí UpdateStaffMemberAsync y ReactivateStaffMemberAsync siguiendo el mismo patrón

        private StaffMemberDto MapToDto(StaffMember staffMember)
        {
            return new StaffMemberDto
            {
                Id = staffMember.Id,
                MecanographicNumber = staffMember.MecanographicNumber,
                ShortName = staffMember.ShortName,
                Email = staffMember.Email,
                Phone = staffMember.Phone,
                OperationalWindow = staffMember.OperationalWindow,
                Status = staffMember.Status.ToString(),
                Qualifications = staffMember.Qualifications.Select(q => new QualificationDto { Id = q.Id, Name = q.Name }).ToList()
            };
        }
    }
}