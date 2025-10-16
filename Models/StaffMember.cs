// En /Models/StaffMember.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PortManagement.Models
{
    // Los DTOs se mantienen igual, estaban bien.
    public enum StaffStatus
    {
        Active,
        Inactive
    }

    public class CreateStaffMemberDto
    {
        [Required]
        public string MecanographicNumber { get; set; }
        [Required]
        public string ShortName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [Phone]
        public string Phone { get; set; }
        public string OperationalWindow { get; set; }
        public List<Guid> QualificationIds { get; set; } = new List<Guid>();
    }

    public class UpdateStaffMemberDto
    {
        public string? ShortName { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [Phone]
        public string? Phone { get; set; }
        public string? OperationalWindow { get; set; }
        public List<Guid>? QualificationIds { get; set; }
    }
    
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
    
    public class StaffMember
    {
        public Guid Id { get; private set; }
        public string MecanographicNumber { get; private set; }
        public string ShortName { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public string OperationalWindow { get; private set; }
        public StaffStatus Status { get; private set; }
        public List<Qualification> Qualifications { get; private set; } = new List<Qualification>();

        // AÑADIDO: Constructor vacío requerido por Entity Framework.
        private StaffMember() {}

        public StaffMember(CreateStaffMemberDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MecanographicNumber))
                throw new ArgumentException("Mecanographic number is required.");
            if (string.IsNullOrWhiteSpace(dto.ShortName))
                throw new ArgumentException("Short name is required.");

            Id = Guid.NewGuid();
            MecanographicNumber = dto.MecanographicNumber;
            ShortName = dto.ShortName;
            Email = dto.Email;
            Phone = dto.Phone;
            OperationalWindow = dto.OperationalWindow;
            Status = StaffStatus.Active;
        }

        public void Update(UpdateStaffMemberDto dto)
        {
            if (dto.ShortName != null) ShortName = dto.ShortName;
            if (dto.Email != null) Email = dto.Email;
            if (dto.Phone != null) Phone = dto.Phone;
            if (dto.OperationalWindow != null) OperationalWindow = dto.OperationalWindow;
        }
        
        public void SetQualifications(List<Qualification> qualifications)
        {
            Qualifications = qualifications ?? new List<Qualification>();
        }

        public void Deactivate()
        {
            if (Status == StaffStatus.Inactive)
                throw new InvalidOperationException("Staff member is already inactive.");
            Status = StaffStatus.Inactive;
        }

        public void Reactivate()
        {
            if (Status == StaffStatus.Active)
                throw new InvalidOperationException("Staff member is already active.");
            Status = StaffStatus.Active;
        }
    }
}